using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlphaEssence.Web.Services;

public class ApiPermissionService : IPermissionService
{
    private readonly IApiClient _apiClient;

    public ApiPermissionService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IEnumerable<PermissaoCargo>> GetAllAsync()
    {
        var list = await _apiClient.GetPermissoesAsync();
        return list.Select(MapToDomain);
    }

    public async Task<PermissaoCargo?> GetByKeyAsync(string key)
    {
        var p = await _apiClient.GetPermissaoByKeyAsync(key);
        return p != null ? MapToDomain(p) : null;
    }

    public async Task<bool> SaveAsync(PermissaoCargo setting)
    {
        var request = new UpdatePermissaoRequest
        {
            CanViewRoles = setting.CanViewRoles,
            CanEditRoles = setting.CanEditRoles
        };
        return await _apiClient.UpdatePermissaoAsync(setting.Key, request);
    }

    public async Task<bool> UpdateRolesAsync(string key, IEnumerable<string> canView, IEnumerable<string> canEdit)
    {
        var request = new UpdatePermissaoRequest
        {
            CanViewRoles = canView.ToList(),
            CanEditRoles = canEdit.ToList()
        };
        return await _apiClient.UpdatePermissaoAsync(key, request);
    }

    public bool IsAllowed(string key, string role, bool edit = false)
    {
        // For Web project, IsAllowed should ideally be checked via Claims (JWT)
        // But if needed, we fetch sync (discouraged but interface requires it)
        var p = _apiClient.GetPermissaoByKeyAsync(key).GetAwaiter().GetResult();
        if (p == null) return false;
        var list = edit ? p.CanEditRoles : p.CanViewRoles;
        return list.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
    }

    private PermissaoCargo MapToDomain(PermissaoCargoDto dto)
    {
        return new PermissaoCargo
        {
            Key = dto.Key,
            CanViewRoles = dto.CanViewRoles,
            CanEditRoles = dto.CanEditRoles
        };
    }
}
