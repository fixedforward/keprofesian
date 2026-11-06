using Microsoft.AspNetCore.Mvc;

namespace ProfesiJemaat.Api.Common;

public static class ControllerBaseExtensions
{
    public static ObjectResult CodedProblem(this ControllerBase controller, int statusCode, string code, string detail)
    {
        var problem = controller.ProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            detail: detail);
        problem.Extensions["code"] = code;
        return new ObjectResult(problem) { StatusCode = statusCode };
    }
}
