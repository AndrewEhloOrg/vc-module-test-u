using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = VirtoCommerce.TestU.Core.ModuleConstants.Security.Permissions;

namespace VirtoCommerce.TestU.Web.Controllers.Api;

[Authorize]
[Route("api/test-u")]
public class TestUController : Controller
{
    // GET: api/test-u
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
