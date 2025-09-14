using System.Reflection;
using FDJUnited.CurrencyConverter.Application.DependencyInjection;
using FDJUnited.CurrencyConverter.Infrastructure.DependencyInjection;
using FDJUnited.CurrencyConverter.API.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using FDJUnited.CurrencyConverter.API.Models;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<SupportedCurrencies>(
    builder.Configuration.GetSection("SupportedCurrencies"));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(options =>
{
    builder.Configuration.GetSection("ExchangerateApi").Bind(options);
    
    if (options.HttpTimeoutSeconds <= 0) options.HttpTimeoutSeconds = 10;
    if (options.CachePeriod <= 0) options.CachePeriod = 60;
    if (options.RetryCount <= 0) options.RetryCount = 3;
    if (options.CircuitBreakerFailures <= 0) options.CircuitBreakerFailures = 5;
    if (options.CircuitBreakerBreakSeconds <= 0) options.CircuitBreakerBreakSeconds = 30;
});

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;


    options.AddPolicy("PerIPLimit", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: ip,
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 25,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });

    });

    options.OnRejected = async (ctx, token) =>
    {
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            ctx.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
        }
        await ctx.HttpContext.Response.WriteAsync("Too Many Requests", token);
    };
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRateLimiter();
app.UseExceptionHandlingMiddleware();

app.MapControllers();
app.Run();
