using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Application.Interfaces; // Essencial para funcionar
using AlphaEssence.Application.DTOs;       // Essencial para funcionar

namespace AlphaEssence.Infrastructure.Services
{
    public class DbSettingsService : ISettingsService
    {
        private readonly AlphaEssenceContext _context;
        private const string GLOBAL_KEY = "ConfiguracoesSistema";

        public DbSettingsService(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task<GlobalSettingsVm> GetGlobalSettingsAsync()
        {
            var entity = await _context.Configuracoes.FirstOrDefaultAsync(x => x.Key == GLOBAL_KEY);
            if (entity == null || string.IsNullOrEmpty(entity.Value))
            {
                return new GlobalSettingsVm();
            }

            try 
            {
                var vm = JsonSerializer.Deserialize<GlobalSettingsVm>(entity.Value);
                return vm ?? new GlobalSettingsVm();
            }
            catch
            {
                return new GlobalSettingsVm();
            }
        }

        public async Task<bool> SaveGlobalSettingsAsync(GlobalSettingsVm settings)
        {
            var json = JsonSerializer.Serialize(settings);
            var entity = await _context.Configuracoes.FirstOrDefaultAsync(x => x.Key == GLOBAL_KEY);
            
            if (entity == null)
            {
                entity = new ConfiguracaoSistema
                {
                    Key = GLOBAL_KEY,
                    Value = json
                };
                await _context.Configuracoes.AddAsync(entity);
            }
            else
            {
                entity.Value = json;
                _context.Configuracoes.Update(entity);
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}

