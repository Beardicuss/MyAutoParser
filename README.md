# MyAutoParser

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](https://github.com/Beardicuss/MyAutoParser/actions)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Version](https://img.shields.io/badge/version-1.0.0-blue)](https://github.com/Beardicuss/MyAutoParser/releases)
[![.NET](https://img.shields.io/badge/.NET-8.0-blueviolet)](https://dotnet.microsoft.com/download)

**MyAutoParser** is a high-performance C# .NET utility designed to scrape, filter, and extract car listing data from MyAuto.ge using PuppeteerSharp.

---

## 📑 Table of Contents
- [Overview](#-overview)
- [✨ Features](#-features)
- [📦 Installation](#-installation)
- [🚀 Quick Start](#-quick-start)
- [🔧 Configuration](#-configuration)
- [🏗️ Architecture](#-architecture)
- [🧪 Testing](#-testing)
- [🤝 Contributing](#-contributing)
- [📄 License](#-license)
- [💬 Support](#-support)

---

## 🔍 Overview
Finding the right car deal on MyAuto.ge can be time-consuming. **MyAutoParser** simplifies this by automating the search process. It fetches raw data directly from the MyAuto API, applies custom filters (like price ranges), and exports the results into a clean, portable JSON format.

It is built for developers and car enthusiasts who want to monitor the market or build their own data-driven automotive tools without manually browsing through thousands of listings.

---

## ✨ Features
- **🎯 Intelligent Filtering:** Specific price range filtering (GEL/USD) and other parameters.
- **🛡️ Anti-Bot Evasion:** Uses `PuppeteerSharp` with custom user-agents and viewport settings to mimic real human browsing.
- **📦 Clean Data Export:** Saves filtered results as structured JSON files directly to your Desktop.
- **⚡ High Performance:** Parallel processing capabilities and efficient memory management for handling large datasets.
- **🔗 Direct Links:** Automated generation of direct product URLs for every found listing.

---

## 📦 Installation

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher.
- A Windows environment (standard for PuppeteerSharp/Chromium execution).

### From Source
1. **Clone the repository:**
   ```bash
   git clone https://github.com/Beardicuss/MyAutoParser.git
   cd MyAutoParser
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build --configuration Release
   ```

---

## 🚀 Quick Start
Run the application directly using the .NET CLI:

```bash
dotnet run
```

### Expected Output:
```text
MyAuto API Parser - Filtering cars with price between 5000 and 8000 GEL

Downloading Chromium browser (first time only)...
✓ Browser ready
Launching headless browser...
✓ Browser initialized

Fetching page 1...
  ✓ Page 1: 30 items
Total pages: 10
Total items: 300
Price filter: 5000 - 8000 GEL

...
✓ Successfully saved!
File: myauto_data_5000-8000_gel_20240506_1740.json
Location: C:\Users\YourUser\Desktop\myauto_data_5000-8000_gel_20240506_1740.json
```

---

## 🔧 Configuration
Configuration is currently managed via constants in `Program.cs`. 

| Parameter | Default | Description |
|-----------|---------|-------------|
| `MIN_PRICE` | `5000` | Minimum price in GEL. |
| `MAX_PRICE` | `8000` | Maximum price in GEL. |
| `API_URL` | `https://api2.myauto.ge/...` | The base MyAuto API endpoint. |

---

## 🏗️ Architecture
The system follows a simple but robust data flow:
1. **Init:** Launches a headless Chromium instance via Puppeteer.
2. **Fetch:** Iteratively requests API pages, simulating realistic network activity.
3. **Parse:** Cleans raw HTML/JSON responses into strongly-typed `CarItem` objects.
4. **Filter:** Applies price and attribute filters to the data stream.
5. **Export:** Serializes the final list into a timestamped JSON file.

---

## 🧪 Testing
The project includes basic build-time validation. To ensure everything is working:

```bash
dotnet build
```

---

## 🤝 Contributing
Contributions are welcome! Please see [CONTRIBUTING.md](.github/CONTRIBUTING.md) for details on our code of conduct and the process for submitting pull requests.

---

## 📄 License
This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for the full text.

- **Permitted:** Commercial use, Modification, Distribution, Private use.

---

## 👥 Acknowledgements
- [PuppeteerSharp](https://github.com/hardkoded/puppeteer-sharp) - The .NET port of Puppeteer.
- [MyAuto.ge](https://myauto.ge) - For providing the data source.

---

## 💬 Support
- **Bugs/Issues:** [Open a GitHub Issue](https://github.com/Beardicuss/MyAutoParser/issues)
- **Email:** beardicuss.dev@gmail.com
- **Discussions:** [GitHub Discussions](https://github.com/Beardicuss/MyAutoParser/discussions)
