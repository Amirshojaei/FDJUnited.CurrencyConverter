using System.Text.Json.Serialization;

namespace FDJUnited.CurrencyConverter.Infrastructure.Providers;

internal class ExchangeRatesResponse
{
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    [JsonPropertyName("conversion_rates")]
    public Dictionary<string, decimal>? ConversionRates { get; set; }
}
