using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using System;
using System.Text;
using System.Net.Http.Headers;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    // Dependency for accessing user data from the database
    private readonly IUserDataAccess _userDataAccess;

    // Constructor: injects dependencies
    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IUserDataAccess userdataAccess
    ) : base(options, logger, encoder, clock)
    {
        _userDataAccess = userdataAccess;
    }

    // Main authentication logic
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Add WWW-Authenticate header for browser pop-up
        // base.Response.Headers.Add("WWW-Authenticate", "Basic realm=\"Access to the robot controller.\"");
        var authHeader = base.Request.Headers["Authorization"].ToString();

        // Check if Authorization header is present and starts with "Basic "
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.Fail("Missing or invalid Authorization header");
        }

        // Extract and decode the Base64 credentials
        var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();

        string decodedCredentials;
        try{
            var credentialBytes = Convert.FromBase64String(encodedCredentials);
            decodedCredentials = Encoding.UTF8.GetString(credentialBytes);
        }
        catch{
            return AuthenticateResult.Fail("Invalid Base64 encoding");
        }

        // Split credentials into email and password
        var parts = decodedCredentials.Split(':', 2);
        if (parts.Length != 2)
        {
            return AuthenticateResult.Fail("invalid credentials format");
        }
        var email = parts[0];
        var password = parts[1];
        
        // Look up the user by email
        var user = await _userDataAccess.GetUserByEmailAsync(email);
        if (user == null)
        {
            Response.StatusCode = 401;
            return AuthenticateResult.Fail("Invalid email or password");
        }

        // Verify the password using Argon2
        if (!Isopoh.Cryptography.Argon2.Argon2.Verify(user.PasswordHash, password))
        {
            Response.StatusCode = 401;
            return AuthenticateResult.Fail("Invalid email or password");
        }

        // Create claims for the authenticated user (name and role)
        var claims = new[]
        {
            new Claim("name", $"{user.FirstName} {user.LastName}"),
            new Claim(ClaimTypes.Role, user.Role ?? ""),
            new Claim("description", user.Description ?? ""),
        };

        // Build the identity and authentication ticket
        var identity = new ClaimsIdentity(claims, "Basic");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        var authTicket = new AuthenticationTicket(claimsPrincipal, Scheme.Name);
        return AuthenticateResult.Success(authTicket);
    }
}

