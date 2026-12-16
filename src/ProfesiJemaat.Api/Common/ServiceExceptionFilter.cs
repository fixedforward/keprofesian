using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using ProfesiJemaat.Common.Errors;

namespace ProfesiJemaat.Api.Common;

public sealed class ServiceExceptionFilter(ProblemDetailsFactory problemDetailsFactory) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not ServiceException exception)
        {
            return;
        }

        var statusCode = ToStatusCode(exception.Kind);
        var problem = problemDetailsFactory.CreateProblemDetails(
            context.HttpContext,
            statusCode,
            detail: exception.Message);
        problem.Extensions["code"] = exception.Code;
        context.Result = new ObjectResult(problem) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }

    private static int ToStatusCode(ServiceErrorKind kind) => kind switch
    {
        ServiceErrorKind.InvalidInput => StatusCodes.Status400BadRequest,
        ServiceErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
        ServiceErrorKind.NotFound => StatusCodes.Status404NotFound,
        ServiceErrorKind.Conflict => StatusCodes.Status409Conflict,
        ServiceErrorKind.RuleViolation => StatusCodes.Status422UnprocessableEntity,
        ServiceErrorKind.TooManyRequests => StatusCodes.Status429TooManyRequests,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };
}
