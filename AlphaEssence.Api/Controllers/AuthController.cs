using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AlphaEssence.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IConfiguration _config;
    private readonly IPermissionService _permissionService;

    public AuthController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        IConfiguration config,
        IPermissionService permissionService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _config = config;
        _permissionService = permissionService;
    }

    /// <summary>Cadastra um novo usuário.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            Nome = request.Nome,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        await _userManager.AddToRoleAsync(user, "User");

        var token = await GenerateToken(user);
        return Ok(token);
    }

    /// <summary>Autentica o usuário e retorna um token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Unauthorized(new { message = "Email ou senha inválidos." });

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded)
            return Unauthorized(new { message = "Email ou senha inválidos." });

        var token = await GenerateToken(user);
        return Ok(token);
    }

    private async Task<AuthResponse> GenerateToken(AppUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var permissions = new List<string>();

        // Buscar permissões baseadas nas roles
        var allPermissions = await _permissionService.GetAllAsync();
        foreach (var role in roles)
        {
            var rolePerms = allPermissions
                .Where(p => p.CanViewRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)) ||
                            p.CanEditRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)))
                .Select(p => p.Key)
                .ToList();
            
            foreach(var p in rolePerms)
            {
                if (!permissions.Contains(p)) permissions.Add(p);
            }
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.Nome),
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        foreach (var perm in permissions)
            claims.Add(new Claim("Permission", perm));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expMinutes = int.Parse(_config["JwtSettings:ExpirationMinutes"] ?? "60");
        var expiration = DateTime.UtcNow.AddMinutes(expMinutes);

        var token = new JwtSecurityToken(
            issuer: _config["JwtSettings:Issuer"],
            audience: _config["JwtSettings:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration,
            UserName = user.Nome,
            Email = user.Email!,
            Roles = roles,
            Permissions = permissions
        };
    }
}
