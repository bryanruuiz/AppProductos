using AppProductos.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AppProductos.Api.Exceptions;

public class BusinessRuleExceptionHandler
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BusinessRuleException businessException)
        {
            return false;
        }

        httpContext.Response.StatusCode =
            StatusCodes.Status400BadRequest;

        var problema = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Regla de negocio no válida",
            Detail = businessException.Message
        };

        await httpContext.Response.WriteAsJsonAsync(
            problema,
            cancellationToken
        );

        return true;
    }
}