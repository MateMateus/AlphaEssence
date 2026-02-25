using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;

namespace AlphaEssence.Infrastructure.Repositories
{
    public class EfBannerRepository : IBannerRepository
    {
        private readonly AlphaEssenceContext _context;

        public EfBannerRepository(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Banner>> ListarAtivosAsync()
        {
            return await _context.Banners
                .Where(b => b.Ativo)
                .OrderBy(b => b.Ordem)
                .ToListAsync();
        }
    }
}
