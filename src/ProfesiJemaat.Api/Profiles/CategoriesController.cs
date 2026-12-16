using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Api.Profiles;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<string>> Get() => Ok(Categories.All);
}
