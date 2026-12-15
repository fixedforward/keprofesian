using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using ProfesiJemaat.Api.UseCases;

namespace ProfesiJemaat.Api.Common;

public sealed class UseCaseExceptionFilter(ProblemDetailsFactory problemDetailsFactory) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not UseCaseException exception)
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

    private static int ToStatusCode(UseCaseErrorKind kind) => kind switch
    {
        UseCaseErrorKind.InvalidInput => StatusCodes.Status400BadRequest,
        UseCaseErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
        UseCaseErrorKind.NotFound => StatusCodes.Status404NotFound,
        UseCaseErrorKind.Conflict => StatusCodes.Status409Conflict,
        UseCaseErrorKind.RuleViolation => StatusCodes.Status422UnprocessableEntity,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };
}
