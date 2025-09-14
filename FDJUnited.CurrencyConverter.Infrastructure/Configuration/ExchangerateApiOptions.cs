namespace FDJUnited.CurrencyConverter.Infrastructure.Configuration;

public class ExchangerateApiOptions
{
    public string BaseUrl { get; set; } 

    public string ApiKey { get; set; } 

    public int HttpTimeoutSeconds { get; set; }

    public int CachePeriod { get; set; } 

    public int RetryCount { get; set; }
    
    public int CircuitBreakerFailures { get; set; }
    
    public int CircuitBreakerBreakSeconds { get; set; } 
}
