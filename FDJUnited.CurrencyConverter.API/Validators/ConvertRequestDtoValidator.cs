using FDJUnited.CurrencyConverter.API.Models;
using FluentValidation;
using Microsoft.Extensions.Options;

public class ConvertRequestDtoValidator : AbstractValidator<ConvertRequest>
{
    public ConvertRequestDtoValidator(IOptions<SupportedCurrencies> opts)
    {
        var set = new HashSet<string>(opts.Value.Value ?? new(), StringComparer.OrdinalIgnoreCase);

        RuleFor(x => x.Amount)
            .GreaterThan(0);            
        RuleFor(x => x.InputCurrency)
            .NotEmpty().Must(x => x.Length == 3 && x.All(char.IsLetter))
            .WithMessage("InputCurrency need to be all letters and exactly 3 char length.")
            .Must(x => set.Contains(x))
            .WithMessage("InputCurrency is not supported.");

        RuleFor(x => x.OutputCurrency)
            .NotEmpty().Must(x => x.Length == 3 && x.All(char.IsLetter))
            .WithMessage("OutputCurrency need to be all letters and exactly 3 char length.")
            .Must(x => set.Contains(x))
            .WithMessage("OutputCurrency is not supported.")
            .Must((convertRequest, outputCurrency) =>
                !string.Equals(outputCurrency, convertRequest.InputCurrency?.Trim(), StringComparison.OrdinalIgnoreCase))
                .WithMessage("InputCurrency and OutputCurrency must be different."); ;
    }
}