namespace FitFileModifier.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SecureController : ControllerBase
{
    [HttpGet("protected")]
    [Authorize]
    public IActionResult GetSecret()
    {
        return Ok("You are authenticated! 🎉");
    }
}
