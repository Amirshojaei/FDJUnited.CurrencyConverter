using FDJUnited.CurrencyConverter.API.Models;
using FDJUnited.CurrencyConverter.Application.Commands.ConvertCurrency;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FDJUnited.CurrencyConverter.API.Controllers;

[EnableRateLimiting("PerIPLimit")]
[ApiController]
[Route("ExchangeService")]
public class ExchangeController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExchangeController(IMediator mediator)
        => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<ConvertResponse>> Convert(
        [FromBody] ConvertRequest request,
        CancellationToken cancellationToken)
    {        
        var command = new ConvertCurrencyCommand(
            Amount: request.Amount,
            InputCurrency: request.InputCurrency,
            OutputCurrency: request.OutputCurrency);

        var result = await _mediator.Send(command, cancellationToken);
        
        var response = new ConvertResponse
        {
            Amount = result.Amount,
            InputCurrency = result.InputCurrency,
            OutputCurrency = result.OutputCurrency,
            Value = result.Value
        };

        return Ok(response);
    }
}
