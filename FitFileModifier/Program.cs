using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Primitives;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text;
using FitFileModifier.Services;
using FitFileModifierLibrary;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.FileProviders;
using System.IO;
using Microsoft.AspNetCore.Http.Timeouts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<HttpClient>(); 
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new ObjectIdJsonConverter());
});

builder.Services.AddRequestTimeouts(options =>
{
    options.DefaultPolicy = new RequestTimeoutPolicy()
    {
        Timeout = TimeSpan.FromMinutes(3)
    };
});

// Add services to the container.
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52428800; // 50 MB
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var config = builder.Configuration;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!)
            )
        };
        
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                await Task.Delay(1); 
                var claimsPrincipal = context.Principal;
                var username = claimsPrincipal?.Identity?.Name;

                // Add your own custom checks here (claims, DB lookups, etc.)
            }
        };
    });

  builder.Services.AddAuthorization();

builder.Services.AddScoped<FitFileLibrary>();
builder.Services.AddScoped<ActivityService>(); 

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.Use(async (context, next) =>
{
    var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
    if (!string.IsNullOrEmpty(authHeader))
    {
        Console.WriteLine($"Authorization header received: {authHeader}");
    }
    else
    {
        Console.WriteLine("No Authorization header received.");
    }

    await next();
});

// Serve Angular static files in production

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication(); 


app.UseRouting(); 
app.UseAuthorization();
app.MapControllers();

app.UseHttpsRedirection();




// // In production, fallback to Angular's index.html for client-side routes
// if (!app.Environment.IsDevelopment())
// {
//     app.MapFallbackToFile("{*path}", "ClientApp/dist/client-app/index.html");
// }
//
// // DEV: Start Angular CLI automatically 
// if (app.Environment.IsDevelopment())
// {
//     app.UseSpa(spa =>
//     {
//         spa.Options.SourcePath = "ClientApp";
//         spa.UseProxyToSpaDevelopmentServer("http://localhost:4200");
//     });
// }
app.Run();
