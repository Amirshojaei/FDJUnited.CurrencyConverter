namespace FDJUnited.CurrencyConverter.API.Models;

public class ConvertRequest
{
    public decimal Amount { get; set; }
    public string InputCurrency { get; set; } = string.Empty;
    public string OutputCurrency { get; set; } = string.Empty;
}
