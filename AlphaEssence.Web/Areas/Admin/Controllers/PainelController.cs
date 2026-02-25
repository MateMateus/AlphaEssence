using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AlphaEssence.Application.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Route("painel")]
    [Area("Admin")]
    public class PainelController : Controller
    {
        private readonly IApiClient _apiClient;

        public PainelController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        /// <summary>
        /// Roteador central. Redireciona o usuário para o dashboard correto baseado em sua Role.
        /// </summary>
        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            if (User.IsInRole("Administrador"))
            {
                return RedirectToAction(nameof(Admin));
            }
            if (User.IsInRole("Gerente"))
            {
                return RedirectToAction(nameof(Gerente));
            }
            
            // Usuário comum vai para o Perfil ou Histórico
            return RedirectToAction("Index", "Usuario", new { area = "" });
        }

        [HttpGet]
        [Route("admin")]
        [Authorize(Policy = "PodeVisualizarDashboard")]
        public async Task<IActionResult> Admin()
        {
            // Busca estatísticas da API
            var stats = await _apiClient.GetVendasStatsAsync("Mes");
            
            var vm = new AlphaEssence.Web.Models.AdminDashboardVm
            {
                TotalVendas = stats.Sum(s => s.Vendas),
                TotalCusto = stats.Sum(s => s.Custo),
                Lucro = stats.Sum(s => s.Vendas - s.Custo),
                ProdutosVendidos = 0 // API stats don't have this yet, or we can approximate
            };

            return View(vm);
        }

        [HttpGet]
        [Route("gerente")]
        [Authorize(Policy = "PodeVisualizarDashboard")]
        public IActionResult Gerente()
        {
            return View();
        }
    }
}
