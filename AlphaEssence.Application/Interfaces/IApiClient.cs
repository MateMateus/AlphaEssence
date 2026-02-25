using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Interfaces
{
    public interface IApiClient
    {
        // Auth
        Task<AuthResponse?> LoginAsync(LoginRequest request);

        // Usuarios
        Task<IEnumerable<PainelUserDto>> GetUsuariosAsync(bool isDeleted = false);
        Task<PainelUserDto?> GetUsuarioByIdAsync(string id);
        Task<PainelUserDto?> CreateUsuarioAsync(PainelCreateUserRequest request);
        Task<bool> UpdateUsuarioAsync(string id, PainelUpdateUserRequest request);
        Task<bool> DeleteUsuarioAsync(string id);
        Task<bool> RestoreUsuarioAsync(string id);
        Task<IEnumerable<string>> GetRolesAsync();

        // Pedidos
        Task<PedidoResponse?> CreatePedidoAsync(CriarPedidoRequest request);
        Task<IEnumerable<PedidoResponse>> GetPedidosAsync();
        Task<PedidoResponse?> GetPedidoByIdAsync(int id);

        // Vendas / Stats (Admin)

        // Produtos
        Task<IEnumerable<ProdutoResponse>> GetProdutosAsync();
        Task<ProdutoResponse?> GetProdutoByIdAsync(int id);
        Task<ProdutoResponse> CreateProdutoAsync(CreateProdutoRequest request);
        Task<bool> UpdateProdutoAsync(int id, UpdateProdutoRequest request);
        Task<bool> UpdateStockAsync(int id, int delta);
        Task<bool> DeleteProdutoAsync(int id);
        Task<string> UploadProdutoImageAsync(int id, Stream imageStream, string fileName);

        // Cupons
        Task<IEnumerable<CouponVm>> GetCouponsAsync();
        Task<CouponVm?> GetCouponAsync(string codigo);
        Task<bool> AddOrUpdateCouponAsync(CouponVm model);
        Task<bool> DeleteCouponAsync(string codigo);

        // Categorias (Público)
        Task<IEnumerable<CategoriaResponse>> GetCategoriasPublicasAsync();

        // Categorias (Painel)
        Task<IEnumerable<PainelCategoriaDto>> GetCategoriasPainelAsync();
        Task<PainelCategoriaDto?> GetCategoriaByIdAsync(int id);
        Task<PainelCategoriaDto?> CreateCategoriaAsync(PainelCategoriaDto request);
        Task<bool> UpdateCategoriaAsync(int id, PainelCategoriaDto request);
        Task<bool> DeleteCategoriaAsync(int id);
        Task<string?> UploadCategoriaImageAsync(int id, Stream imageStream, string fileName);

        // Banners
        Task<IEnumerable<BannerResponse>> GetBannersAsync();
        Task<BannerResponse?> GetBannerByIdAsync(int id);
        Task<BannerResponse?> CreateBannerAsync(CriarBannerRequest request);
        Task<bool> UpdateBannerAsync(int id, AtualizarBannerRequest request);
        Task<bool> DeleteBannerAsync(int id);
        Task<BannerResponse?> UploadBannerImagesAsync(int id, Stream? desktopStream, string? desktopFileName, Stream? mobileStream, string? mobileFileName);
        Task<HomeBannerSettings> GetHomeBannerAsync();
        Task<bool> SaveHomeBannerAsync(HomeBannerSettings settings);

        // Vendas
        Task<IEnumerable<SaleStatDto>> GetVendasStatsAsync(string period);
        Task<IEnumerable<VendaDetalhadaDto>> GetVendasDetalhadasAsync(string period, string label);

        // Administração
        Task<IEnumerable<LogAuditoriaDto>> GetLogsAsync();
        Task<bool> CreateLogAsync(CriarLogAuditoriaRequest log);
        Task<IEnumerable<PermissaoCargoDto>> GetPermissoesAsync();
        Task<PermissaoCargoDto?> GetPermissaoByKeyAsync(string key);
        Task<bool> UpdatePermissaoAsync(string key, UpdatePermissaoRequest request);
    }
}
