
FDJUnited.CurrencyConverter — README
====================================

A lightweight HTTP API built with **.NET 8**, **Clean Architecture**, and **CQRS** to convert currencies
using the **ExchangeRate-API** (free tier). The service includes **in-memory caching** and **API rate limiting**.

-------------------------------------------------------------------------------
RUN LOCALLY
-------------------------------------------------------------------------------
1) Build and run the API:
   dotnet build
   dotnet run --project FDJUnited.CurrencyConverter.API

2) Swagger UI (Development):
   https://localhost:7144/swagger

-------------------------------------------------------------------------------
ENDPOINT
-------------------------------------------------------------------------------
POST /ExchangeService

Request:
{
  "amount": 5,
  "inputCurrency": "AUD",
  "outputCurrency": "USD"
}

Response:
{
  "amount": 5,
  "inputCurrency": "AUD",
  "outputCurrency": "USD",
  "value": 3.28
}

-------------------------------------------------------------------------------

IF I HAD MORE TIME
-------------------------------------------------------------------------------
- Apply additional design patterns around the exchange-rate provider to make replacing
  the third-party API possible with the least code change.
- Use environment variables and environment secrets for production-readiness:
  configure the list of supported currencies, API key, retry counts, and etc.
