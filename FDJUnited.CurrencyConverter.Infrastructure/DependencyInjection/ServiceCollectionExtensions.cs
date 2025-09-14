using FDJUnited.CurrencyConverter.Domain.Interfaces;
using FDJUnited.CurrencyConverter.Infrastructure.Configuration;
using FDJUnited.CurrencyConverter.Infrastructure.Providers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;

namespace FDJUnited.CurrencyConverter.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        Action<ExchangerateApiOptions> configureOptions)
    {
        services.Configure(configureOptions);

        services.AddMemoryCache();

        services.AddHttpClient<IExchangeRateProvider, ExchangeRateProvider>((sp, http) =>
        {
            var opt = sp.GetRequiredService<IOptions<ExchangerateApiOptions>>().Value;

            if (string.IsNullOrWhiteSpace(opt.BaseUrl))
                throw new InvalidOperationException("BaseUrl for Exchangerate is not configured.");
            if (string.IsNullOrWhiteSpace(opt.ApiKey))
                throw new InvalidOperationException("ApiKey for Exchangerate is not configured.");

            http.BaseAddress = new Uri(opt.BaseUrl, UriKind.Absolute);
            http.Timeout = TimeSpan.FromSeconds(opt.HttpTimeoutSeconds);
        })
        .AddPolicyHandler((sp, request) =>
        {
            var opt = sp.GetRequiredService<IOptions<ExchangerateApiOptions>>().Value;
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(r => (int)r.StatusCode == 429)
                .CircuitBreakerAsync(opt.CircuitBreakerFailures, TimeSpan.FromSeconds(opt.CircuitBreakerBreakSeconds));
        });

        return services;
    }
}
