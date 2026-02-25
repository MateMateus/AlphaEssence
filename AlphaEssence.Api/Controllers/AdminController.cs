using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlphaEssence.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class AdminController : ControllerBase
{
    private readonly IAuditService _auditService;
    private readonly IPermissionService _permissionService;

    public AdminController(IAuditService auditService, IPermissionService permissionService)
    {
        _auditService = auditService;
        _permissionService = permissionService;
    }

    // --- Auditoria ---

    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs()
    {
        var logs = await _auditService.GetAllAsync();
        var dtos = logs.Select(l => new LogAuditoriaDto
        {
            Id = l.Id,
            Timestamp = l.Timestamp,
            UserName = l.UserName,
            Role = l.Role,
            Action = l.Action,
            Resource = l.Resource,
            Details = l.Details
        });
        return Ok(dtos);
    }

    [HttpPost("logs")]
    public async Task<IActionResult> CreateLog(CriarLogAuditoriaRequest request)
    {
        var entry = new LogAuditoria
        {
            Timestamp = DateTime.UtcNow,
            UserName = User.Identity?.Name ?? string.Empty,
            Role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
            Action = request.Action,
            Resource = request.Resource,
            Details = request.Details
        };
        await _auditService.AddAsync(entry);
        return Ok();
    }

    // --- Permissões ---

    [HttpGet("permissoes")]
    public async Task<IActionResult> GetPermissoes()
    {
        var list = await _permissionService.GetAllAsync();
        var dtos = list.Select(p => new PermissaoCargoDto
        {
            Key = p.Key,
            CanViewRoles = p.CanViewRoles,
            CanEditRoles = p.CanEditRoles
        });
        return Ok(dtos);
    }

    [HttpGet("permissoes/{key}")]
    public async Task<IActionResult> GetPermissao(string key)
    {
        var p = await _permissionService.GetByKeyAsync(key);
        if (p == null) return NotFound();

        return Ok(new PermissaoCargoDto
        {
            Key = p.Key,
            CanViewRoles = p.CanViewRoles,
            CanEditRoles = p.CanEditRoles
        });
    }

    [HttpPut("permissoes/{key}")]
    public async Task<IActionResult> UpdatePermissao(string key, UpdatePermissaoRequest request)
    {
        var success = await _permissionService.UpdateRolesAsync(key, request.CanViewRoles, request.CanEditRoles);
        if (!success) return NotFound();
        return Ok();
    }
}
