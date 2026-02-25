using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Dtos;
using System.Threading.Tasks;
using System;
using System.Globalization;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarPromocao")]
    [Route("painel/promocoes")]
    [Area("Admin")]
    public class PromocaoController : Controller
    {
        private readonly IApiClient _apiClient;

        public PromocaoController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var list = await _apiClient.GetCouponsAsync();
            return View(list);
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarPromocao")]
        [Route("adicionar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarCupom(string Codigo, string Percentual, bool Ativo, DateTime? Inicio, DateTime? Fim)
        {
            var codigo = (Codigo ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                TempData["Erro"] = "Informe o código do cupom.";
                return RedirectToAction(nameof(Index));
            }

            var rawPct = (Percentual ?? string.Empty).Trim();
            decimal pct;
            if (!decimal.TryParse(rawPct, NumberStyles.Number, CultureInfo.CurrentCulture, out pct) &&
                !decimal.TryParse(rawPct.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out pct))
            {
                TempData["Erro"] = "Percentual inválido.";
                return RedirectToAction(nameof(Index));
            }
            pct = Math.Clamp(pct, 0m, 100m);

            if (Inicio.HasValue && Inicio.Value.Date < DateTime.Today)
            {
                TempData["Erro"] = "A data de início não pode ser anterior a hoje.";
                return RedirectToAction(nameof(Index));
            }

            if (Fim.HasValue && Fim.Value.Date < DateTime.Today)
            {
                TempData["Erro"] = "A data de término não pode ser anterior a hoje.";
                return RedirectToAction(nameof(Index));
            }

            if (Inicio.HasValue && Fim.HasValue && Fim.Value < Inicio.Value)
            {
                TempData["Erro"] = "A data de término deve ser posterior à data de início.";
                return RedirectToAction(nameof(Index));
            }

            var ok = await _apiClient.AddOrUpdateCouponAsync(new CouponVm
            {
                Codigo = codigo,
                Percentual = pct,
                Ativo = Ativo,
                Inicio = Inicio,
                Fim = Fim
            });
            TempData[ok ? "Ok" : "Erro"] = ok ? "Cupom salvo." : "Falha ao salvar cupom.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Policy = "PodeExcluirPromocao")]
        [Route("remover")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverCupom(string codigo)
        {
            var ok = await _apiClient.DeleteCouponAsync(codigo);
            TempData[ok ? "Ok" : "Erro"] = ok ? "Cupom removido." : "Cupom não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Policy = "PodeVisualizarBanner")]
        [Route("banners")]
        public async Task<IActionResult> Banners()
        {
            var settings = await _apiClient.GetHomeBannerAsync();
            return View(settings);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarBanner")]
        [Route("banners")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarBanner(HomeBannerSettings model)
        {
            var ok = await _apiClient.SaveHomeBannerAsync(model);
            TempData[ok ? "Ok" : "Erro"] = ok ? "Banner salvo." : "Falha ao salvar banner.";
            return RedirectToAction(nameof(Banners));
        }
    }
}
