using FDJUnited.CurrencyConverter.Application.Common;
using FDJUnited.CurrencyConverter.Domain.Interfaces;
using MediatR;

namespace FDJUnited.CurrencyConverter.Application.Commands.ConvertCurrency;

public class ConvertCurrencyCommandHandler
    : IRequestHandler<ConvertCurrencyCommand, ConvertCurrencyResult>
{
    private readonly IExchangeRateProvider _rateProvider;

    public ConvertCurrencyCommandHandler(IExchangeRateProvider rateProvider)
        => _rateProvider = rateProvider;

    public async Task<ConvertCurrencyResult> Handle(
        ConvertCurrencyCommand request,
        CancellationToken cancellationToken)
    {
        var rate = await _rateProvider.GetRateAsync(
            request.InputCurrency,
            request.OutputCurrency,
            cancellationToken);

        var raw = request.Amount * rate;
        var rounded = Math.Round(raw, ApplicationConstants.MoneyDecimalPlaces, ApplicationConstants.MoneyRounding);

        return new ConvertCurrencyResult(
            Amount: request.Amount,
            InputCurrency: request.InputCurrency,
            OutputCurrency: request.OutputCurrency,
            Value: rounded
        );
    }
}
