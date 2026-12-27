using System.Text.Json.Serialization;
using Dynastream.Fit;
using FitFileModifier.Data.Db.Activities;
using FitFileModifier.Services;
using FitFileModifierLibrary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Text.Json;
using FitFileModifier.Data.Web;

namespace FitFileModifier.Controllers;

[Authorize]
[Route("api/[controller]")]
public class ActivityController : Controller
{
    private readonly FitFileLibrary _library; 
    private readonly IConfiguration _configuration;
    private readonly ActivityService _activityService;
    private readonly HttpClient _httpClient;
    public ActivityController(FitFileLibrary library, IConfiguration configuration, ActivityService activityService, HttpClient httpClient)
    {
        _library = library;
        _configuration = configuration;
        _activityService = activityService;
        _httpClient = httpClient; 
        
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FitFileModifier API");
    }
    
    [RequestFormLimits(MultipartBodyLengthLimit = 104857600)] // 100 MB
    [RequestSizeLimit(104857600)]
    [HttpPost("UploadFitFile")]
    public async Task<IActionResult> UploadFitFile(IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            var userName = User.Identity?.Name;

            var s = file.OpenReadStream();
            var fitDecoder = new FitDecoder(s, Dynastream.Fit.File.Activity);
            
            fitDecoder.Decode();
            fitDecoder.DatabaseData.FileName = file.FileName; 
            
            var dbRecord = await _activityService.AddRecordCollection(fitDecoder, userName, cancellationToken);

            #region -- Old Code --

            // string name = ""; 
            // if (activity.SubSport != SubSport.Generic)
            // {
            //     name = activity.SubSport.ToString();
            // }
            // else if (activity.Sport == Sport.Generic)
            // {
            //     name = activity.SportName;
            // }
            // else
            // {
            //     name = activity.Sport.ToString(); 
            // }
            //
            // // Get then Name 
            // if (activity.PositionLat != null && activity.PositionLon != null)
            // {
            //     var lat = ToDegrees(activity.PositionLat.Value); 
            //     var lon = ToDegrees(activity.PositionLon.Value);
            //     
            //     string url = $"https://nominatim.openstreetmap.org/reverse?lat={lat}&lon={lon}&format=json";
            //     var response = await _httpClient.GetAsync(url);
            //     if (response.IsSuccessStatusCode)
            //     {
            //         response.EnsureSuccessStatusCode();
            //
            //         var json = await response.Content.ReadAsStringAsync();
            //         var location = JsonSerializer.Deserialize<Location>(json);
            //
            //         if (location != null)
            //         {
            //             if (location.Address.City != null) name = $"{name} - {location.Address.City}";
            //             else if (location.Address.Village != null) name = $"{name} - {location.Address.Village}";
            //             else if (location.Address.Country != null) name = $"{name} - {location.Address.Country}";
            //             else if (location.Address.State != null) name = $"{name} - {location.Address.State}";
            //             else
            //             {
            //                 Console.WriteLine("Unknown Location");
            //             }
            //         }
            //         else
            //         {
            //             Console.WriteLine("Location is Null");
            //         }
            //     }
            //     else
            //     {
            //         Console.WriteLine("Error Getting Activity Location"); 
            //         Console.WriteLine($"  {url}");
            //     }
            // }

            //var actvityDb = ActivityDb.Create(activity, name);

            // var dbRecord = await _activityService.AddActivity(actvityDb, cancellationToken);

            #endregion

            return Created($"/api/Activity/{dbRecord.Id}", dbRecord);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);

            #if DEBUG
            return StatusCode(500, ex.Message);
            #else 
            return StatusCode(500, "Error"); 
            #endif
        }
    }

    [HttpGet()]
    public async Task<IActionResult> GetActivities(CancellationToken cancellationToken)
    {
        var userName = User.Identity?.Name;
        
        var activities = await _activityService.GetActivities(userName, cancellationToken);
        return Ok(activities); 
    }

    [HttpGet("{activityId}")]
    public async Task<IActionResult> GetActivityById(string activityId, CancellationToken cancellationToken)
    {
        var userName = User.Identity?.Name;
        
        var activity = await _activityService.GetActivityById(userName, activityId, cancellationToken);
        
        if(activity is null) return NotFound();
        return Ok(activity); 
    }
    
    private double ToDegrees(int semicircles) => semicircles * (180.0 / Math.Pow(2, 31));
}