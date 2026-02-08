using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class AuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public AuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
                                 ILoggerFactory logger,
                                 UrlEncoder encoder,
                                 ISystemClock clock) : base(options, logger, encoder, clock)
    { }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var token = Request.Headers["Authorization"].ToString().Split(' ').Last();
        Console.WriteLine(token); 
        if (string.IsNullOrEmpty(token))
        {
            return AuthenticateResult.Fail("Unauthorized");
        }

        // Validate the token (your custom logic here)
        if (token != "valid-token")
        {
            return AuthenticateResult.Fail("Invalid token");
        }

        var claims = new[] {
            new Claim(ClaimTypes.Name, "Custom User")
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
