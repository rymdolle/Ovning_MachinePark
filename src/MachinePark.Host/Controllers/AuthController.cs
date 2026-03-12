using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace MachinePark.Host.Controllers;

[ApiController]
[Route("auth")]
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

    [HttpPost("logout")]
    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        Response.Cookies.Delete("access_token");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }

    private record TokenResponse(string Token);
}

public record LoginRequest(string Username, string Password, string? ReturnUrl);



