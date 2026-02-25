using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    public interface IBannerRepository
    {
        Task<IEnumerable<Banner>> ListarAtivosAsync();
    }
}
