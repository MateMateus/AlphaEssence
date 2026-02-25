using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Web.Models;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarEstoque")]
    [Area("Admin")]
    public class EstoqueController : Controller
    {
        private readonly IApiClient _apiClient;

        public EstoqueController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var produtos = await _apiClient.GetProdutosAsync();

            var vm = produtos.Select(p => new EstoqueVm
            {
                Id = p.Id,
                Nome = p.Nome,
                ImagemPrincipal = p.ImagemUrl,
                Categoria = p.Categoria,
                Estoque = p.Estoque,
                Preco = p.Preco
            }).OrderBy(x => x.Nome).ToList();

            return View(vm);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarEstoque")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Atualizar(int id, int novaQuantidade)
        {
            if (novaQuantidade < 0)
            {
                TempData["Erro"] = "A quantidade não pode ser negativa.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var produto = await _apiClient.GetProdutoByIdAsync(id);
                if (produto == null) return NotFound();

                var updateRequest = new UpdateProdutoRequest
                {
                    Nome = produto.Nome,
                    Descricao = produto.Descricao,
                    Preco = produto.Preco,
                    Custo = 0, // Need to handle this or the API should allow partial update
                    ImagemUrl = produto.ImagemUrl,
                    Estoque = novaQuantidade,
                    Beneficios = produto.Beneficios
                };

                var ok = await _apiClient.UpdateProdutoAsync(id, updateRequest);
                if (ok)
                {
                    TempData["Ok"] = "Estoque atualizado com sucesso.";
                }
                else
                {
                    TempData["Erro"] = "Erro ao atualizar estoque na API.";
                }
            }
            catch (System.Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar estoque: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

