using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace FitFileModifier.Data.Web;

public class Location
{
    [JsonPropertyName("address")]
    public Address Address { get; set; }
}

public class Address
{
    [JsonPropertyName("city")]
    public string City { get; set; }
    [JsonPropertyName("state")]
    public string State { get; set; }
    [JsonPropertyName("county")]
    public string County { get; set; }
    [JsonPropertyName("country")]
    public string Country { get; set; }
    [JsonPropertyName("village")]
    public string Village { get; set; }
}