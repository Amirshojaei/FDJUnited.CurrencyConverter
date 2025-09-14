namespace FDJUnited.CurrencyConverter.Domain.Interfaces;

public interface IExchangeRateProvider
{
    Task<decimal> GetRateAsync(string baseCurrency, string targetCurrency, CancellationToken cancellationToken = default);
}
