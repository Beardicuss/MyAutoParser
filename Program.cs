using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using PuppeteerSharp;

namespace MyAutoParser;

internal class Program
{
    private const string API_URL = "https://api2.myauto.ge/ka/products?TypeID=0&ForRent=0&Mans=41&CurrencyID=3&MileageType=1&Page=";
    private const string PRODUCT_BASE_URL = "https://myauto.ge/ka/pr/";
    private const decimal MIN_PRICE = 5000;
    private const decimal MAX_PRICE = 8000;
    private static IBrowser browser;
    private static IPage page;

    static async Task Main(string[] args)
    {
        Console.WriteLine("MyAuto API Parser - Filtering cars with price between 5000 and 6000 GEL\n");

        try
        {
            await InitializeBrowser();

            await FetchAllData();

            await browser.CloseAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
            Console.WriteLine($"Details: {ex.StackTrace}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    private static async Task InitializeBrowser()
    {
        Console.WriteLine("Downloading Chromium browser (first time only)...");

        var browserFetcher = new BrowserFetcher();
        await browserFetcher.DownloadAsync();

        Console.WriteLine("✓ Browser ready");
        Console.WriteLine("Launching headless browser...\n");

        var launchOptions = new LaunchOptions
        {
            Headless = true,
            Args = new[]
            {
                "--no-sandbox",
                "--disable-setuid-sandbox",
                "--disable-blink-features=AutomationControlled"
            }
        };

        browser = await Puppeteer.LaunchAsync(launchOptions);
        page = await browser.NewPageAsync();

        // Set realistic viewport
        await page.SetViewportAsync(new ViewPortOptions
        {
            Width = 1920,
            Height = 1080
        });

        await page.SetUserAgentAsync("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.0.0 Safari/537.36");

        Console.WriteLine("✓ Browser initialized");
    }

    private static async Task<ApiResponse> FetchPageWithPuppeteer(int pageNum)
    {
        try
        {
            string url = API_URL + pageNum;
            Console.WriteLine($"Fetching page {pageNum}...");

            var response = await page.GoToAsync(url, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.Networkidle2 },
                Timeout = 30000
            });

            await Task.Delay(2000);

            var content = await page.GetContentAsync();

            string jsonContent = content;

            // If it's wrapped in HTML tags, extract the JSON
            if (content.Contains("<pre>"))
            {
                var preStart = content.IndexOf("<pre>") + 5;
                var preEnd = content.IndexOf("</pre>");
                if (preStart > 0 && preEnd > preStart)
                {
                    jsonContent = content.Substring(preStart, preEnd - preStart);
                }
            }
            else if (content.Contains("<body>"))
            {
                var bodyStart = content.IndexOf("<body>") + 6;
                var bodyEnd = content.IndexOf("</body>");
                if (bodyStart > 0 && bodyEnd > bodyStart)
                {
                    jsonContent = content.Substring(bodyStart, bodyEnd - bodyStart).Trim();
                }
            }

            var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonContent);

            if (apiResponse?.Data?.Items != null)
            {
                Console.WriteLine($"  ✓ Page {pageNum}: {apiResponse.Data.Items.Count} items");
                return apiResponse;
            }
            else
            {
                Console.WriteLine($"  ✗ Page {pageNum}: No valid data");
                return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ✗ Error on page {pageNum}: {ex.Message}");
            return null;
        }
    }

    private static async Task FetchAllData()
    {
        try
        {
            Console.WriteLine("Fetching first page to get total count...\n");
            var firstPageResponse = await FetchPageWithPuppeteer(1);

            if (firstPageResponse == null || firstPageResponse.Data == null)
            {
                Console.WriteLine("Error: Failed to retrieve data from first page");
                return;
            }

            int totalPages = firstPageResponse.Data.Meta.LastPage;
            int totalItems = firstPageResponse.Data.Meta.Total;

            Console.WriteLine($"\nTotal pages: {totalPages}");
            Console.WriteLine($"Total items: {totalItems}");
            Console.WriteLine($"Price filter: {MIN_PRICE} - {MAX_PRICE} GEL\n");

            var allFilteredData = new List<FilteredCarData>();

            // Process first page
            var filteredFirstPage = FilterData(firstPageResponse.Data.Items);
            allFilteredData.AddRange(filteredFirstPage);
            Console.WriteLine($"Page 1: {filteredFirstPage.Count} cars in price range");

            // Fetch and process remaining pages
            for (int pageNum = 2; pageNum <= 10; pageNum++)
            {
                var pageResponse = await FetchPageWithPuppeteer(pageNum);
                if (pageResponse?.Data?.Items != null)
                {
                    var filteredPageData = FilterData(pageResponse.Data.Items);
                    allFilteredData.AddRange(filteredPageData);
                    Console.WriteLine($"Page {pageNum}: {filteredPageData.Count} cars in price range");
                }

                // Small delay to avoid overwhelming the server
                await Task.Delay(1000);
            }

            // Save results
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string fileName = $"myauto_data_{MIN_PRICE}-{MAX_PRICE}_gel_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            string filePath = Path.Combine(desktopPath, fileName);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string jsonString = JsonSerializer.Serialize(allFilteredData, options);
            await File.WriteAllTextAsync(filePath, jsonString);

            Console.WriteLine($"\n========================================");
            Console.WriteLine($"✓ Successfully saved!");
            Console.WriteLine($"========================================");
            Console.WriteLine($"File: {fileName}");
            Console.WriteLine($"Location: {filePath}");
            Console.WriteLine($"Total records: {allFilteredData.Count}");
            Console.WriteLine($"Price range: {MIN_PRICE} - {MAX_PRICE} GEL");
            Console.WriteLine($"Pages processed: {totalPages}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during data fetch: {ex.Message}");
        }
    }

    private static List<FilteredCarData> FilterData(List<CarItem> items)
    {
        var filtered = new List<FilteredCarData>();

        foreach (var item in items)
        {
            // Filter by price range (5000 < price_value < 6000)
            if (item.PriceValue > MIN_PRICE && item.PriceValue < MAX_PRICE)
            {
                filtered.Add(new FilteredCarData
                {
                    CarId = item.CarId,
                    CarDesc = item.CarDesc,
                    CarModel = item.CarModel,
                    EngineVolume = item.EngineVolume,
                    FuelTypeId = item.FuelTypeId,
                    GearTypeId = item.GearTypeId,
                    ManId = item.ManId,
                    ModelId = item.ModelId,
                    PriceUsd = item.PriceUsd,
                    PriceValueGel = item.PriceValue,
                    OrderDate = item.OrderDate,
                    ProductUrl = $"{PRODUCT_BASE_URL}{item.CarId}"
                });
            }
        }

        return filtered;
    }
}