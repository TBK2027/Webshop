using GamerGear.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
namespace GamerGear.API.Middleware;
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, detail) = exception switch
        {
            ConflictException => (409, exception.Message),
            ArgumentException => (400, exception.Message),
            _ => (500, "Váratlan szerverhiba.")
        };
        if (status == 500) logger.LogError(exception, "Váratlan szerverhiba");
        await Results.Problem(statusCode: status, detail: detail).ExecuteAsync(context);
        return true;
    }
}
