namespace FDJUnited.CurrencyConverter.Application.Commands.ConvertCurrency;

public record ConvertCurrencyResult(
    decimal Amount,
    string InputCurrency,
    string OutputCurrency,
    decimal Value
);
