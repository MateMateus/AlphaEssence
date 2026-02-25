using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    public interface IAuditService
    {
        Task AddAsync(LogAuditoria entry);
        Task ClearAsync();
        Task<IReadOnlyList<LogAuditoria>> GetAllAsync();
    }
}
