using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using AlphaEssence.Web.Services;
using AlphaEssence.Web.Models;
using System;

namespace AlphaEssence.Web.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly IApiClient _apiClient;

        public ProdutoController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Detalhes(int id)
        {
            var produto = await _apiClient.GetProdutoByIdAsync(id);
            if (produto == null) return NotFound();

            // Metadados
            string categoria = !string.IsNullOrWhiteSpace(produto.Categoria) ? produto.Categoria : "Produto";

            ViewBag.Specs = new List<KeyValuePair<string, string>>
            {
                new("Categoria", categoria)
            };

            // Produtos relacionados
            var todos = await _apiClient.GetProdutosAsync();
            var relacionados = todos
                .Where(p => p.Id != produto.Id && p.Categoria == categoria)
                .Take(4)
                .ToList();

            ViewBag.Relacionados = relacionados;

            return View(produto);
        }

        [HttpGet]
        public async Task<IActionResult> Categoria(string categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria)) return RedirectToAction("Index", "Home");

            var todos = await _apiClient.GetProdutosAsync();

            var filtrados = todos
                .Where(p => string.Equals(p.Categoria ?? string.Empty, categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ViewBag.CategoriaNome = categoria;
            return View("Categoria", filtrados);
        }
    }
}
