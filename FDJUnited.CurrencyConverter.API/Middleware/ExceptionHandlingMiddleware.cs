using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FDJUnited.CurrencyConverter.API.Middleware;

public static class ExceptionHandlingExtensions
{
    public static void UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var feature = context.Features.Get<IExceptionHandlerPathFeature>();
                var exception = feature?.Error;

                int status;
                string title;
                string detail;

                switch (exception)
                {
                    case ArgumentException ex:
                        status = StatusCodes.Status400BadRequest;
                        title = "Bad Request";
                        detail = ex.Message;
                        break;


                    case InvalidOperationException ex:
                        status = StatusCodes.Status400BadRequest;
                        title = "Bad Request";
                        detail = ex.Message;
                        break;

                    case HttpRequestException ex when ex.StatusCode == HttpStatusCode.NotFound:
                        status = StatusCodes.Status404NotFound;
                        title = "Bad Request";
                        detail = ex.Message;
                        break;

                    case HttpRequestException ex:
                        status = StatusCodes.Status503ServiceUnavailable;
                        title = "Service Unavailable";
                        detail = ex.Message;
                        break;

                    default:
                        status = StatusCodes.Status500InternalServerError;
                        title = "An unexpected error occurred.";
                        detail = "Please try again later.";
                        break;
                }

                var problem = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = detail,
                };

                context.Response.StatusCode = status;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(problem);
            });
        });
    }
}
