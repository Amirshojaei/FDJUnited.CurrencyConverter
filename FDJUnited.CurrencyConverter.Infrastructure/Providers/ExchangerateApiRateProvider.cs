using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using FDJUnited.CurrencyConverter.Domain.Interfaces;
using FDJUnited.CurrencyConverter.Infrastructure.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FDJUnited.CurrencyConverter.Infrastructure.Providers;

public class ExchangeRateProvider : IExchangeRateProvider
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ExchangerateApiOptions _options;
    
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ExchangeRateProvider(
        HttpClient httpClient,
        IMemoryCache memoryCache,
        IOptions<ExchangerateApiOptions> options)
    {
        _http = httpClient;
        _cache = memoryCache;
        _options = options.Value;
    }

    public async Task<decimal> GetRateAsync(string baseCurrency, string targetCurrency, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(baseCurrency))
            throw new ArgumentException("Base currency is required.", nameof(baseCurrency));
        if (string.IsNullOrWhiteSpace(targetCurrency))
            throw new ArgumentException("Target currency is required.", nameof(targetCurrency));

        var baseCode = baseCurrency.Trim().ToUpperInvariant();
        var targetCode = targetCurrency.Trim().ToUpperInvariant();
        var cacheKey = CacheKey(baseCode, targetCode);
        
        if (_cache.TryGetValue<decimal>(cacheKey, out var cached))
            return cached;
        
        var gate = _locks.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {            
            if (_cache.TryGetValue<decimal>(cacheKey, out cached))
                return cached;
            
            var Url = $"/v6/{_options.ApiKey}/latest/{baseCode}";
            using var request = new HttpRequestMessage(HttpMethod.Get, Url);
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException($"Base currency '{baseCode}' not supported by ExchangeRate.");

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"HTTP error from ExchangeRate API. HTTP {(int)response.StatusCode}", null, response.StatusCode);

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var payload = await JsonSerializer.DeserializeAsync<ExchangeRatesResponse>(stream, JsonOptions, cancellationToken)
                          ?? throw new InvalidOperationException("Failed to parse exchange rate response.");

            if (payload.ConversionRates is null || !payload.ConversionRates.TryGetValue(targetCode, out var rate))
                throw new InvalidOperationException($"Target currency '{targetCode}' not found.");
            
            var cachePeriod = TimeSpan.FromMinutes(_options.CachePeriod);
            _cache.Set(cacheKey, rate, cachePeriod);
            return rate;
        }
        finally
        {
            gate.Release();
        }
    }

    private static string CacheKey(string @base, string target) => $"{@base}->{target}";
}
