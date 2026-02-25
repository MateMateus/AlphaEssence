using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Interfaces
{
    public interface IPromotionsService
    {
        /// <summary>Lista cupons ativos.</summary>
        Task<IEnumerable<CouponVm>> GetCouponsAsync();

        /// <summary>Adiciona/atualiza um cupom.</summary>
        Task<bool> AddOrUpdateCouponAsync(CouponVm model);

        /// <summary>Exclui um cupom pelo código.</summary>
        Task<bool> DeleteCouponAsync(string codigo);

        /// <summary>Obtém configurações do banner da Home.</summary>
        Task<HomeBannerSettings> GetHomeBannerAsync();

        /// <summary>Salva configurações do banner da Home.</summary>
        Task<bool> SaveHomeBannerAsync(HomeBannerSettings settings);

        /// <summary>Obtém um cupom válido pelo código.</summary>
        Task<CouponVm?> GetCouponAsync(string codigo);
    }
}
