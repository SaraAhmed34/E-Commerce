global using Microsoft.AspNetCore.Mvc;
global using ServicesAbstraction;
global using Shared.DataTransferObject;
global using Shared.DataTransferObject.Products;
using System.Security.Claims;


namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class APIController : ControllerBase
    {
        protected string GetEmailFromToken() => User.FindFirstValue(ClaimTypes.Email)!;
    }
}
