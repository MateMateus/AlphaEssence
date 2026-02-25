using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    public interface IPermissionService
    {
        Task<IEnumerable<PermissaoCargo>> GetAllAsync();
        Task<PermissaoCargo?> GetByKeyAsync(string key);
        Task<bool> SaveAsync(PermissaoCargo setting);
        Task<bool> UpdateRolesAsync(string key, IEnumerable<string> canView, IEnumerable<string> canEdit);
        bool IsAllowed(string key, string role, bool edit = false);
    }
}
