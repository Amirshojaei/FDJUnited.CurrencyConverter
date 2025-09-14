using System.Text;
using FDJUnited.CurrencyConverter.Infrastructure.Configuration;
using FDJUnited.CurrencyConverter.Infrastructure.Providers;
using Microsoft.Extensions.Caching.Memory;
using NUnit.Framework.Legacy;
using NUnit.Framework;
using System.Net;
using Microsoft.Extensions.Options;

namespace FDJUnited.CurrencyConverter.UnitTest.InfrastructureTests;
public class ExchangeRateProviderTests
{
    [Test]
    public async Task GetRateAsync_Succeeds()
    {
        var messageHandler = new HttpMessageHandlerMock
        {
            Responder = (req, ct) =>
            {
                var json = """
                { "result":"success",
                  "conversion_rates": { "USD": 0.70 }
                }
                """;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = Json(json) });
            }
        };
        using var client = BuildClient(messageHandler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var provider = new ExchangeRateProvider(client, cache, Options.Create(CreateOptions()));

        var rate1 = await provider.GetRateAsync("AUD", "USD");
        var rate2 = await provider.GetRateAsync("AUD", "USD");

        Assert.That(rate1, Is.EqualTo(0.70m));
        Assert.That(rate2, Is.EqualTo(0.70m));
        Assert.That(messageHandler.Calls, Is.EqualTo(1));
    }

    [Test]
    public void GetRateAsync_MissingTargetCurrency_Throws_Exception()
    {
        var handler = new HttpMessageHandlerMock
        {
            Responder = (req, ct) =>
            {
                var json = """
                { "result":"success",
                  "conversion_rates": { "EUR": 0.62 }
                }
                """;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = Json(json) });
            }
        };
        using var client = BuildClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var provider = new ExchangeRateProvider(client, cache, Options.Create(CreateOptions()));

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => provider.GetRateAsync("AUD", "USD"));
        StringAssert.Contains("Target currency", ex!.Message);
    }


    [Test]
    public void GetRateAsync_MissingBaseCurrency_Throws_Exception()
    {

        var handler = new HttpMessageHandlerMock
        {
            Responder = (req, ct) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound))
        };
        using var client = BuildClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var provider = new ExchangeRateProvider(client, cache, Options.Create(CreateOptions()));

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => provider.GetRateAsync("XXX", "USD"));
        StringAssert.Contains("Base currency", ex!.Message);
    }

    [Test]
    public async Task GetRateAsync_Concurrency_ShouldWork()
    {        
        var handler = new HttpMessageHandlerMock
        {
            Responder = async (req, ct) =>
            {
                await Task.Delay(150, ct);
                var json = """
                { "result":"success",
                  "conversion_rates": { "USD": 0.70 }
                }
                """;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = Json(json) };
            }
        };
        using var client = BuildClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var provider = new ExchangeRateProvider(client, cache, Options.Create(CreateOptions()));

        var task1 = provider.GetRateAsync("AUD", "USD");
        var task2 = provider.GetRateAsync("AUD", "USD");
        var results = await Task.WhenAll(task1, task2);

        Assert.That(results[0], Is.EqualTo(0.70m));
        Assert.That(results[1], Is.EqualTo(0.70m));
        Assert.That(handler.Calls, Is.EqualTo(1));
    }

    private static HttpClient BuildClient(HttpMessageHandlerMock handler)
    {
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://Amir-api.com")
        };
        return client;
    }

    private static ExchangerateApiOptions CreateOptions() => new()
    {
        ApiKey = "Amir_ApiKey",
        CachePeriod = 60,
        HttpTimeoutSeconds = 10
    };

    private static StringContent Json(string s) =>
        new StringContent(s, Encoding.UTF8, "application/json");
}

internal class HttpMessageHandlerMock : HttpMessageHandler
{
    public int Calls => _calls;
    private int _calls;

    public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>? Responder { get; set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _calls);
        if (Responder is null)
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        return Responder(request, cancellationToken);
    }
}
