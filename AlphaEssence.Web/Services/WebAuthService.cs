using System.Security.Claims;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using AlphaEssence.Web.Services;

namespace AlphaEssence.Web.Services;

public class WebAuthService : IAuthService
{
    private readonly IApiClient _apiClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public WebAuthService(IApiClient apiClient, IHttpContextAccessor httpContextAccessor)
    {
        _apiClient = apiClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> LoginAsync(string email, string password, bool rememberMe)
    {
        var request = new LoginRequest { Email = email, Password = password };
        var response = await _apiClient.LoginAsync(request);

        if (response == null || string.IsNullOrEmpty(response.Token))
            return false;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, response.Email), // Usando email como ID ou o ID real se vier no DTO
            new(ClaimTypes.Name, response.UserName),
            new(ClaimTypes.Email, response.Email),
            new("AccessToken", response.Token) // Guardando o JWT como claim no ticket do cookie
        };

        foreach (var role in response.Roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        foreach (var perm in response.Permissions)
            claims.Add(new Claim("Permission", perm));

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            ExpiresUtc = response.Expiration
        };

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
            
            return true;
        }

        return false;
    }

    public async Task LogoutAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    public string? GetUserId(ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public Task<AuthResult> RegisterAndLoginAsync(string email, string password, string nomeCompleto)
    {
        // Neste estágio, registro ainda pode precisar de ajuste na API ou chamamos o endpoint de registro se existir
        // Por enquanto, focamos no Login. Se necessário, implementamos o Register via API também.
        return Task.FromResult(new AuthResult { Succeeded = false, Errors = new[] { "Registro via API ainda não implementado no WebAuthService." } });
    }
}
