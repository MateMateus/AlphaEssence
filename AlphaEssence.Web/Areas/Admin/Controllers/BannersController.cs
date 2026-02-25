using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Linq;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarBanner")]
    [Area("Admin")]
    public class BannersController : Controller
    {
        private readonly IApiClient _apiClient;

        public BannersController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _apiClient.GetBannersAsync();
            return View(banners);
        }

        [HttpGet]
        [Authorize(Policy = "PodeCriarBanner")]
        public IActionResult Create()
        {
            return View(new CriarBannerRequest { Ativo = true });
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarBanner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CriarBannerRequest request, IFormFile? desktopFile, IFormFile? mobileFile)
        {
            if (desktopFile == null || mobileFile == null)
            {
                ModelState.AddModelError("", "As imagens Desktop e Mobile são obrigatórias.");
                return View(request);
            }

            if (ModelState.IsValid)
            {
                var created = await _apiClient.CreateBannerAsync(request);
                if (created != null)
                {
                    // Upload images to API
                    await _apiClient.UploadBannerImagesAsync(created.Id, 
                        desktopFile?.OpenReadStream(), desktopFile?.FileName,
                        mobileFile?.OpenReadStream(), mobileFile?.FileName);
                    
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Erro ao criar banner na API.");
            }
            return View(request);
        }

        [HttpGet]
        [Authorize(Policy = "PodeEditarBanner")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var banner = await _apiClient.GetBannerByIdAsync(id.Value);
            if (banner == null) return NotFound();

            var request = new AtualizarBannerRequest
            {
                Id = banner.Id,
                Ordem = banner.Ordem,
                Ativo = banner.Ativo,
                UrlRedirecionamento = banner.UrlRedirecionamento,
                DesktopImageUrl = banner.DesktopImageUrl,
                MobileImageUrl = banner.MobileImageUrl
            };

            return View(request);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarBanner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AtualizarBannerRequest request, IFormFile? desktopFile, IFormFile? mobileFile)
        {
            if (id != request.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var ok = await _apiClient.UpdateBannerAsync(id, request);
                if (ok)
                {
                    if (desktopFile != null || mobileFile != null)
                    {
                        await _apiClient.UploadBannerImagesAsync(id, 
                            desktopFile?.OpenReadStream(), desktopFile?.FileName,
                            mobileFile?.OpenReadStream(), mobileFile?.FileName);
                    }
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Erro ao atualizar banner na API.");
            }
            return View(request);
        }

        [HttpGet]
        [Authorize(Policy = "PodeExcluirBanner")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var banner = await _apiClient.GetBannerByIdAsync(id.Value);
            if (banner == null) return NotFound();

            return View(banner);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = "PodeExcluirBanner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _apiClient.DeleteBannerAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
