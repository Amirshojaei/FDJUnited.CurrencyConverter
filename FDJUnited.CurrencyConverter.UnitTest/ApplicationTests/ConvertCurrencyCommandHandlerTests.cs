using FDJUnited.CurrencyConverter.Application.Commands.ConvertCurrency;
using FDJUnited.CurrencyConverter.Domain.Interfaces;
using Moq;
using NUnit.Framework;

namespace FDJUnited.CurrencyConverter.UnitTest.ApplicationTests;

public class ConvertCurrencyCommandHandlerTests
{
    [Test]
    public async Task ConvertCurrencyCommandHandler_Success()
    {
        var rateProvider = new Mock<IExchangeRateProvider>();
        rateProvider
            .Setup(p => p.GetRateAsync("AUD", "USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0.70m);

        var handler = new ConvertCurrencyCommandHandler(rateProvider.Object);
        var cmd = new ConvertCurrencyCommand(5m, "AUD", "USD");

        var result = await handler.Handle(cmd, CancellationToken.None);

        Assert.That(result.Value, Is.EqualTo(3.5m));
        rateProvider.Verify(p => p.GetRateAsync("AUD", "USD", It.IsAny<CancellationToken>()), Times.Once);
    }
}

