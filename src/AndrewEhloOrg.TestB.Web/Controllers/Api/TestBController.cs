using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestB.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestB.Web.Controllers.Api;

[Authorize]
[Route("api/test-b")]
public class TestBController : Controller
{
    // GET: api/test-b
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
