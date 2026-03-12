using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachinePark.Host.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IHttpClientFactory httpClientFactory) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginRequest request)
    {
        var returnUrl = request.ReturnUrl ?? "/";

        var client = httpClientFactory.CreateClient("Identity");
        var response = await client.PostAsJsonAsync("api/v1/auth/token", new
        {
            username = request.Username,
            password = request.Password,
        });

        if (!response.IsSuccessStatusCode)
            return Redirect($"/login?error=invalid_credentials&returnUrl={Uri.EscapeDataString(returnUrl)}");

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
        if (tokenResponse is null)
            return Redirect($"/login?error=invalid_credentials&returnUrl={Uri.EscapeDataString(returnUrl)}");

        // Set the JWT as an HttpOnly cookie so WASM can't touch it directly
        Response.Cookies.Append("access_token", tokenResponse.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
        });

        // Sign in with cookie auth so server-side Blazor & middleware know the user
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, request.Username),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Redirect(returnUrl);
    }

    /// <summary>
    /// Returns the JWT from the HttpOnly access_token cookie so the WASM client
    /// can bootstrap its TokenProvider after a page load.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var token = Request.Cookies["access_token"];
        if (token is null)
            return Unauthorized();

        var username = User.Identity?.Name ?? string.Empty;
        return Ok(new MeResponse(username, token));
    }

    [HttpPost("logout")]
    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        Response.Cookies.Delete("access_token");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }

    private record TokenResponse(string Token);
    private record MeResponse(string Username, string Token);
}

public record LoginRequest(string Username, string Password, string? ReturnUrl);
