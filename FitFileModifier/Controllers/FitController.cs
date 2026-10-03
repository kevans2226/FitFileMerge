using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Dynastream.Fit;
using FitFileModifier.Data.Db.Activities;
using FitFileModifier.Services;
using Microsoft.AspNetCore.Mvc;
using FitFileModifierLibrary;
using FitFileModifierLibrary.Data.Activity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using Activity = FitFileModifierLibrary.Data.Activity.Activity;
using DateTime = System.DateTime;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FitFileModifier.Controllers
{
    
    [Route("api/[controller]")]
    public class FitController : Controller
    {
        private readonly FitFileLibrary _library; 
        private readonly IConfiguration _configuration;
        private readonly ActivityService _activityService;
        private static Dictionary<string, List<string>> _messages = new Dictionary<string, List<string>>();
        public FitController(FitFileLibrary library, IConfiguration configuration, 
                             ActivityService activityService)
        {
            _library = library;
            _configuration = configuration;
            _activityService = activityService;
            
        }
        
        [HttpPost("FixWahoo")]
        public async Task<IActionResult> FixWahoo(IFormFile f)
        {
            var s = f.OpenReadStream();
            var output = await _library.FixWahooMultiSport(s);
            output.Seek(0, SeekOrigin.Begin); 
            var bytes = output.ToArray();

            return File(bytes, "application/octet-stream", "Wahoo-Fix.fit");
        }

        [HttpPost("FixForm")]
        public async Task<IActionResult> FixForm(IFormFile f)
        {
            var s = f.OpenReadStream();
            var output = await _library.FixFormGoggles(s); 
            output.Seek(0, SeekOrigin.Begin);
            var bytes = output.ToArray();
            
            return File(bytes, "application/octet-stream", "Goggle-Fix.fit");
        }

        [HttpPost("MegerVirtual")]
        public async Task<IActionResult> MergeVirtualWithComputer(IFormFile comp, IFormFile[] virt, [FromQuery] string id = "0")
        {
            try
            {
                _messages.Add(id, new List<string>());

                _library.ConsoleMessageEvent += async (sender, args) =>
                {
                    var time = DateTime.Now.ToString("hh:mm:ss");
                    _messages[id].Add(args);
                    Console.WriteLine($"{time}: {args}");
                };

                var garminStream = comp.OpenReadStream();
                List<Stream> zwiftStreams = new List<Stream>();
                foreach (var v in virt)
                {
                    zwiftStreams.Add(v.OpenReadStream());
                }

                var output = await _library.MergeFile(garminStream, zwiftStreams);
                output.Seek(0, SeekOrigin.Begin);
                var bytes2 = output.ToArray();
                return File(bytes2, "application/octet-stream", "Merge-Virtual.fit");
                
                // var check =  _library.CheckFitFile(output);
                // if (check)
                // {
                //     output.Seek(0, SeekOrigin.Begin);
                //
                //     var bytes = output.ToArray();
                //     Console.WriteLine($"Returning the file size {bytes.Length}");
                //
                //     _messages[id].Add("Finished");
                //     return File(bytes, "application/octet-stream", "Merge-Virtual.fit");
                // }
                // else
                // {
                //     _messages[id].Add("Finished");
                //     throw new Exception("No Session is message found");
                // }
            }

            catch(Exception ex) { 
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine(ex.Message); 
                Console.WriteLine(ex.GetBaseException().GetType().ToString());
                var innerEx = ex.InnerException;
                while (innerEx != null)
                {
                    Console.WriteLine(innerEx.Message); 
                    innerEx = innerEx.InnerException;
                }
                _messages[id].Add("Finished"); 
                return StatusCode(500, ex.Message); 
            }
        }
        
        [HttpPut("AddSubSport")]
        public IActionResult AddSubSport(IFormFile fil, string subSport)
        {
            var s = fil.OpenReadStream();
            var output = FitFileLibrary.AddSubSport(s, subSport);

            output.Seek(0, SeekOrigin.Begin);
            var bytes = output.ToArray();

            return File(bytes, "application/octet-stream", "ChangeSport.fit"); 
            

        }

        [HttpGet("Messages/{id}")]
        public async Task GetMessages(string id, CancellationToken token)
        {
            Response.Headers.Add("Content-Type", "text/event-stream");
            Response.Headers.Add("Cache-Control", "no-cache");
            Response.Headers.Add("Connection", "keep-alive");

            await Task.Delay(3000, token); 
            
            while (!token.IsCancellationRequested)
            {
                List<int> deletes = new List<int>();
                for (var i = 0; i < _messages[id].Count; i++)
                {
                    deletes.Add(i);
                    await Response.WriteAsync(
                        $"data: {_messages[id][i]}\n\n",
                        token
                    );
                }

                foreach (var d in deletes)
                {
                    _messages[id].Remove(_messages[id][d]); 
                }
                
                deletes.Clear();
                await Task.Delay(1000, token); 
            }
            
            
        }
    
        [Authorize]
        [HttpGet("User")]
        public IActionResult GetUser() { 
            var user = User.Identity.Name; 

            return Ok(user); 
        }
    }
}

