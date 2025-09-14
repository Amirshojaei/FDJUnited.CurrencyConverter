using MediatR;

namespace FDJUnited.CurrencyConverter.Application.Commands.ConvertCurrency;

public record ConvertCurrencyCommand(
    decimal Amount,
    string InputCurrency,
    string OutputCurrency
) : IRequest<ConvertCurrencyResult>;
