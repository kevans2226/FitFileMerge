using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using FitFileModifier.Controllers;
using FitFileModifier.Services;
using FitFileModifierLibrary;
using Microsoft.AspNetCore.Authorization;

[ApiExplorerSettings(IgnoreApi = true)]
[AllowAnonymous]
[Route("api/[controller]")]
[ApiController]
public class WebController : ControllerBase
{
    private readonly FitFileLibrary _library; 
    private readonly IConfiguration _configuration;
    private readonly ActivityService _activityService;
    public WebController(FitFileLibrary library, IConfiguration configuration, ActivityService activityService)
    {
        _library = library; 
        _configuration = configuration; 
        _activityService = activityService;
    }
    [AllowAnonymous]
    [HttpPost("MergeVirtual")]
    public async Task<IActionResult> Upload([FromForm] IFormFile bikeComputerFile, [FromForm] IFormFileCollection virtualFiles)
    {
        Console.WriteLine("Upload the web"); 
        FitController fit = new FitController(_library, _configuration, _activityService); 
        Random random = new Random(DateTime.Now.Millisecond);   
        return await fit.MergeVirtualWithComputer(bikeComputerFile, virtualFiles.ToArray(), HttpContext.User.Identity.Name + random.NextInt64().ToString()); 
    }
    
    [AllowAnonymous]
    [HttpGet("Test")]
    public IActionResult Test() { 
        return Ok("Ok"); 
    }
}
