using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyAutoParser;

// Models for API response
public class ApiResponse
{
    [JsonPropertyName("data")]
    public DataContainer Data { get; set; }
}

public class DataContainer
{
    [JsonPropertyName("items")]
    public List<CarItem> Items { get; set; }

    [JsonPropertyName("meta")]
    public MetaInfo Meta { get; set; }
}

public class MetaInfo
{
    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("per_page")]
    public int PerPage { get; set; }

    [JsonPropertyName("current_page")]
    public int CurrentPage { get; set; }

    [JsonPropertyName("last_page")]
    public int LastPage { get; set; }
}

public class CarItem
{
    [JsonPropertyName("car_id")]
    public long CarId { get; set; }

    [JsonPropertyName("car_desc")]
    public string CarDesc { get; set; }

    [JsonPropertyName("car_model")]
    public string CarModel { get; set; }

    [JsonPropertyName("engine_volume")]
    public int EngineVolume { get; set; }

    [JsonPropertyName("fuel_type_id")]
    public int FuelTypeId { get; set; }

    [JsonPropertyName("gear_type_id")]
    public int GearTypeId { get; set; }

    [JsonPropertyName("man_id")]
    public int ManId { get; set; }

    [JsonPropertyName("model_id")]
    public int ModelId { get; set; }

    [JsonPropertyName("price_usd")]
    public decimal PriceUsd { get; set; }

    [JsonPropertyName("price_value")]
    public decimal PriceValue { get; set; }

    [JsonPropertyName("order_date")]
    public string OrderDate { get; set; }
}

// Filtered model with only needed fields
public class FilteredCarData
{
    [JsonPropertyName("car_id")]
    public long CarId { get; set; }

    [JsonPropertyName("car_desc")]
    public string CarDesc { get; set; }

    [JsonPropertyName("car_model")]
    public string CarModel { get; set; }

    [JsonPropertyName("engine_volume")]
    public int EngineVolume { get; set; }

    [JsonPropertyName("fuel_type_id")]
    public int FuelTypeId { get; set; }

    [JsonPropertyName("gear_type_id")]
    public int GearTypeId { get; set; }

    [JsonPropertyName("man_id")]
    public int ManId { get; set; }

    [JsonPropertyName("model_id")]
    public int ModelId { get; set; }

    [JsonPropertyName("price_usd")]
    public decimal PriceUsd { get; set; }

    [JsonPropertyName("price_value")]
    public decimal PriceValueGel { get; set; }

    [JsonPropertyName("order_date")]
    public string OrderDate { get; set; }

    [JsonPropertyName("product_url")]
    public string ProductUrl { get; set; }
}