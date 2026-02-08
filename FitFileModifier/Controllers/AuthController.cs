using System.Security.Cryptography;
using FitFileModifier.Data.Output;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;

namespace FitFileModifier.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitFileModifier.Services;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;
    private readonly IConfiguration _config;

    public AuthController(UserService userService, IConfiguration config)
    {
        _userService = userService;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginDto dto)
    {
        var success = await _userService.RegisterUser(dto.Username, dto.Password);
        return success ? Ok("User registered.") : BadRequest("Username already exists.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!await _userService.ValidateUser(dto.Username, dto.Password))
            return Unauthorized();

        var accessToken = await CreateToken(dto.Username); 

        return Ok(accessToken);
    }

    private async Task<TokenReturn> CreateToken(string userName)
    {
        // Create Access Token (1 hour)
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, userName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var accessToken = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        var accessTokenString = new JwtSecurityTokenHandler().WriteToken(accessToken);

        // Generate Refresh Token (random, secure string)
        var refreshToken = GenerateRefreshToken();

        // Save refresh token to DB or in-memory cache along with username + expiry
        await _userService.SaveRefreshToken(userName, refreshToken, DateTime.UtcNow.AddDays(14));

        var tokenReturn = new TokenReturn()
        {
            AccessToken = accessTokenString,
            RefreshToken = refreshToken,
            TokenExpiry = DateTime.UtcNow.AddHours(1),
            RefreshExpiry = DateTime.UtcNow.AddDays(14)
        };

        return tokenReturn; 
    }

    private string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
    
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest request)
    {
        var existingToken = await _userService.GetRefreshToken(request.RefreshToken);
        if (existingToken == null || existingToken.ExpiryDate < DateTime.UtcNow)
            return Unauthorized();

        var accesToken = await CreateToken(existingToken.Username);
        return Ok(accesToken); 
    }
    


    public class LoginDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
