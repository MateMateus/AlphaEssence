using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Web.Models; // Importante: Usar o ViewModel
// using AlphaEssence.Domain.Entities; // Removi para não confundir

namespace AlphaEssence.Web.Services
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // --- PEDIDOS ---

        public async Task<PedidoResponse?> CreatePedidoAsync(CriarPedidoRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/pedidos", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<PedidoResponse>();
        }

        public async Task<IEnumerable<PedidoResponse>> GetPedidosAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<PedidoResponse>>("api/pedidos") ?? [];
        }

        public async Task<PedidoResponse?> GetPedidoByIdAsync(int id)
        {
            try { return await _httpClient.GetFromJsonAsync<PedidoResponse>($"api/pedidos/{id}"); }
            catch { return null; }
        }

        // --- PRODUTOS ---

        public async Task<IEnumerable<ProdutoResponse>> GetProdutosAsync()
        {
            var produtos = await _httpClient.GetFromJsonAsync<IEnumerable<ProdutoResponse>>("api/produtos") ?? [];
            foreach (var p in produtos)
            {
                p.ImagemUrl = NormalizeUrl(p.ImagemUrl);
            }
            return produtos;
        }

        public async Task<ProdutoResponse?> GetProdutoByIdAsync(int id)
        {
            try
            {
                var p = await _httpClient.GetFromJsonAsync<ProdutoResponse>($"api/produtos/{id}");
                if (p != null) p.ImagemUrl = NormalizeUrl(p.ImagemUrl);
                return p;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        private string? NormalizeUrl(string? url)
        {
            if (string.IsNullOrEmpty(url)) return url;
            if (url.StartsWith("http")) return url;
            if (url.StartsWith("data:")) return url;
            
            // Se começa com /, é um caminho relativo no servidor da API
            if (url.StartsWith("/"))
                return $"{_httpClient.BaseAddress}{url.TrimStart('/')}";

            // Se for uma string longa sem espaços e sem /, provavelmente é Base64 vindo do Painel Desktop
            if (url.Length > 100)
                return $"data:image/png;base64,{url}";

            return url;
        }

        public async Task<ProdutoResponse> CreateProdutoAsync(CreateProdutoRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/produtos", request);
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<ProdutoResponse>())!;
        }

        public async Task<bool> UpdateProdutoAsync(int id, UpdateProdutoRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/produtos/{id}", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateStockAsync(int id, int delta)
        {
            var response = await _httpClient.PatchAsJsonAsync($"api/produtos/{id}/estoque", new { Delta = delta });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteProdutoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/produtos/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<string> UploadProdutoImageAsync(int id, Stream imageStream, string fileName)
        {
            using var content = new MultipartFormDataContent();
            using var streamContent = new StreamContent(imageStream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
            content.Add(streamContent, "file", fileName);

            var response = await _httpClient.PostAsync($"api/produtos/{id}/imagem", content);
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<ImageUploadResponse>();
            return result?.Url ?? string.Empty;
        }

        private class ImageUploadResponse { public string Url { get; set; } = string.Empty; }

        // --- CUPONS ---
        // ... (Mantendo os outros métodos conforme já existentes)

        public async Task<IEnumerable<CouponVm>> GetCouponsAsync()
        {
            var coupons = await _httpClient.GetFromJsonAsync<IEnumerable<CouponVm>>("api/promotions/coupons");
            return coupons ?? new List<CouponVm>();
        }

        public async Task<CouponVm?> GetCouponAsync(string codigo)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<CouponVm>($"api/promotions/coupons/{codigo}");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<bool> AddOrUpdateCouponAsync(CouponVm model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/promotions/coupons", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteCouponAsync(string codigo)
        {
            var response = await _httpClient.DeleteAsync($"api/promotions/coupons/{codigo}");
            return response.IsSuccessStatusCode;
        }

        // --- CATEGORIAS ---

        public async Task<IEnumerable<CategoriaResponse>> GetCategoriasPublicasAsync()
        {
            var categorias = await _httpClient.GetFromJsonAsync<IEnumerable<CategoriaResponse>>("api/categorias") ?? [];
            foreach (var c in categorias)
            {
                c.ImagemUrl = NormalizeUrl(c.ImagemUrl);
            }
            return categorias;
        }

        public async Task<IEnumerable<PainelCategoriaDto>> GetCategoriasPainelAsync()
        {
            var categorias = await _httpClient.GetFromJsonAsync<IEnumerable<PainelCategoriaDto>>("api/categorias/painel") ?? [];
            foreach (var c in categorias)
            {
                c.ImagemUrl = NormalizeUrl(c.ImagemUrl);
            }
            return categorias;
        }

        public async Task<PainelCategoriaDto?> GetCategoriaByIdAsync(int id)
        {
            try
            {
                var cat = await _httpClient.GetFromJsonAsync<PainelCategoriaDto>($"api/categorias/{id}");
                if (cat != null) cat.ImagemUrl = NormalizeUrl(cat.ImagemUrl);
                return cat;
            }
            catch { return null; }
        }

        public async Task<PainelCategoriaDto?> CreateCategoriaAsync(PainelCategoriaDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/categorias", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<PainelCategoriaDto>();
        }

        public async Task<bool> UpdateCategoriaAsync(int id, PainelCategoriaDto request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/categorias/{id}", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteCategoriaAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/categorias/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<string?> UploadCategoriaImageAsync(int id, Stream imageStream, string fileName)
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(imageStream), "file", fileName);

            var response = await _httpClient.PostAsync($"api/categorias/{id}/imagem", content);
            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadFromJsonAsync<dynamic>();
            return result?.url;
        }

        // --- Banners ---

        public async Task<IEnumerable<BannerResponse>> GetBannersAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<BannerResponse>>("api/banners") ?? [];
        }

        public async Task<BannerResponse?> GetBannerByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<BannerResponse>($"api/banners/{id}");
            }
            catch { return null; }
        }

        public async Task<BannerResponse?> CreateBannerAsync(CriarBannerRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/banners", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<BannerResponse>();
        }

        public async Task<bool> UpdateBannerAsync(int id, AtualizarBannerRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/banners/{id}", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteBannerAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/banners/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<BannerResponse?> UploadBannerImagesAsync(int id, Stream? desktopStream, string? desktopFileName, Stream? mobileStream, string? mobileFileName)
        {
            using var content = new MultipartFormDataContent();
            if (desktopStream != null)
                content.Add(new StreamContent(desktopStream), "desktopFile", desktopFileName ?? "desktop.jpg");
            if (mobileStream != null)
                content.Add(new StreamContent(mobileStream), "mobileFile", mobileFileName ?? "mobile.jpg");

            var response = await _httpClient.PostAsync($"api/banners/{id}/images", content);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<BannerResponse>();
        }

        public async Task<HomeBannerSettings> GetHomeBannerAsync()
        {
            return await _httpClient.GetFromJsonAsync<HomeBannerSettings>("api/promotions/banner") ?? new HomeBannerSettings();
        }

        public async Task<bool> SaveHomeBannerAsync(HomeBannerSettings settings)
        {
            var response = await _httpClient.PostAsJsonAsync("api/promotions/banner", settings);
            return response.IsSuccessStatusCode;
        }

        // --- Vendas ---

        public async Task<IEnumerable<SaleStatDto>> GetVendasStatsAsync(string period)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<SaleStatDto>>($"api/vendas/stats?period={period}") ?? [];
        }

        public async Task<IEnumerable<VendaDetalhadaDto>> GetVendasDetalhadasAsync(string period, string label)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<VendaDetalhadaDto>>($"api/vendas/detalhes?period={period}&label={label}") ?? [];
        }

        // --- Administração ---

        public async Task<IEnumerable<LogAuditoriaDto>> GetLogsAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<LogAuditoriaDto>>("api/admin/logs") ?? [];
        }

        public async Task<bool> CreateLogAsync(CriarLogAuditoriaRequest log)
        {
            var resp = await _httpClient.PostAsJsonAsync("api/admin/logs", log);
            return resp.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<PermissaoCargoDto>> GetPermissoesAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<PermissaoCargoDto>>("api/admin/permissoes") ?? [];
        }

        public async Task<PermissaoCargoDto?> GetPermissaoByKeyAsync(string key)
        {
            try { return await _httpClient.GetFromJsonAsync<PermissaoCargoDto>($"api/admin/permissoes/{key}"); }
            catch { return null; }
        }

        public async Task<bool> UpdatePermissaoAsync(string key, UpdatePermissaoRequest request)
        {
            var resp = await _httpClient.PutAsJsonAsync($"api/admin/permissoes/{key}", request);
            return resp.IsSuccessStatusCode;
        }

        // --- AUTH ---

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        // --- USUARIOS ---

        public async Task<IEnumerable<PainelUserDto>> GetUsuariosAsync(bool isDeleted = false)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<PainelUserDto>>($"api/usuarios?isDeleted={isDeleted}") ?? [];
        }

        public async Task<PainelUserDto?> GetUsuarioByIdAsync(string id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<PainelUserDto>($"api/usuarios/{id}");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<PainelUserDto?> CreateUsuarioAsync(PainelCreateUserRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/usuarios", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<PainelUserDto>();
        }

        public async Task<bool> UpdateUsuarioAsync(string id, PainelUpdateUserRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/usuarios/{id}", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteUsuarioAsync(string id)
        {
            var response = await _httpClient.DeleteAsync($"api/usuarios/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RestoreUsuarioAsync(string id)
        {
            var response = await _httpClient.PatchAsync($"api/usuarios/{id}/restore", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<string>> GetRolesAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<string>>("api/usuarios/roles") ?? [];
        }
    }
}