using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachinePark.Host.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IHttpClientFactory httpClientFactory, ILogger<AuthController> logger) : ControllerBase
{
    private const string AccessTokenCookieName = "access_token";
    private const string RefreshTokenCookieName = "refresh_token";
    private readonly HttpClient _client = httpClientFactory.CreateClient("Identity");

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginRequest request)
    {
        var returnUrl = request.ReturnUrl ?? "/";

        var response = await _client.PostAsJsonAsync("api/v1/auth/token", new
        {
            username = request.Username,
            password = request.Password,
        });

        var errorUrl = $"/login?error=invalid_credentials&returnUrl={Uri.EscapeDataString(returnUrl)}";
        if (!response.IsSuccessStatusCode)
            return Redirect(errorUrl);

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
        if (tokenResponse is null)
            return Redirect(errorUrl);

        SetTokenCookies(tokenResponse);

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
    [HttpGet("me", Name = nameof(Me))]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var token = Request.Cookies[AccessTokenCookieName];
        if (token is null)
            return Unauthorized();

        if (!await VerifyTokenAsync(token))
        {
            // Token is invalid so attempt to refresh so the client don't
            // have to handle this case on its first load
            logger.LogTrace("Access token invalid, attempting refresh");
            var refreshToken = Request.Cookies[RefreshTokenCookieName];
            if (refreshToken is null)
                return Unauthorized();
            var response = await RefreshTokenAsync(refreshToken);
            if (response is null)
                return Unauthorized();
            token = response.Token;
            SetTokenCookies(response);
        }

        var username = User.Identity?.Name ?? string.Empty;
        return Ok(new MeResponse(username, token));
    }

    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        Response.Cookies.Delete(AccessTokenCookieName);
        Response.Cookies.Delete(RefreshTokenCookieName);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/");
    }

    [HttpPost("refresh")]
    [Authorize]
    public async Task<IActionResult> RefreshToken()
    {
        var token = Request.Cookies[RefreshTokenCookieName];
        if (token is null)
            return Unauthorized();

        var tokenResponse = await RefreshTokenAsync(token);
        if (tokenResponse is null)
            return Unauthorized();

        SetTokenCookies(tokenResponse);
        return Ok(new { Token = tokenResponse.Token });
    }

    private async Task<bool> VerifyTokenAsync(string token)
    {
        logger.LogTrace("Verifying token");
        var request = new HttpRequestMessage(HttpMethod.Get, "api/v1/auth/verify");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _client.SendAsync(request);
        return response.IsSuccessStatusCode;
    }

    private async Task<TokenResponse?> RefreshTokenAsync(string refreshToken)
    {
        logger.LogTrace("Refreshing token");
        var response = await _client.PostAsJsonAsync("api/v1/auth/token/refresh", new { Token = refreshToken });

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TokenResponse>();
    }

    private void SetTokenCookies(TokenResponse response)
    {
        logger.LogTrace("Setting token cookies");
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
        };
        Response.Cookies.Append(AccessTokenCookieName, response.Token, options);
        Response.Cookies.Append(RefreshTokenCookieName, response.RefreshToken, options);
    }

    private record TokenResponse
    {
        public required string Token { get; set; }

        [JsonPropertyName("refresh_token")]
        public required string RefreshToken { get; set; }
    }

    private record MeResponse(string Username, string Token);
}
public record LoginRequest(string Username, string Password, string? ReturnUrl = null);
