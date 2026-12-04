using Gam106School.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Gam106School.Common;

public sealed class BusinessExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<BusinessExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            BusinessException business => (business.StatusCode, business.Title, business.Message),
            _ => (StatusCodes.Status500InternalServerError, "Đã xảy ra lỗi", "Đã xảy ra lỗi không mong muốn.")
        };

        if (exception is not BusinessException)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            }
        });
    }
}
