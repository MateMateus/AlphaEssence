using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using AlphaEssence.Web.Models;
using AlphaEssence.Domain.Entities;
using System.IO;
using System;
using Microsoft.AspNetCore.Http; // For IFormFile

using AlphaEssence.Web.Services;
using AlphaEssence.Application.Dtos;
namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Controller responsável por páginas de produto, navegação por categoria e gestão de catálogo.
    /// </summary>
    [Area("Admin")]
    public class ProdutoController : Controller
    {
        private readonly IApiClient _apiClient;
        private readonly IAuditService _auditService;

        public ProdutoController(IApiClient apiClient, IAuditService auditService)
        {
            _apiClient = apiClient;
            _auditService = auditService;
        }

        // =================================================================================================
        // ÁREA ADMINISTRATIVA (GESTÃO)
        // =================================================================================================

        [HttpGet]
        [Authorize(Policy = "PodeVisualizarProduto")]
        [Route("painel/produtos")]
        public async Task<IActionResult> Gerenciar()
        {
            var produtosResponse = await _apiClient.GetProdutosAsync();
            var produtos = produtosResponse.Select(p => new ProdutoViewModel
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco,
                ImagemPrincipal = p.ImagemUrl,
                Categoria = p.Categoria,
                Estoque = p.Estoque,
                Beneficios = p.Beneficios
            }).ToList();

            return View(produtos);
        }

        [HttpGet]
        [Authorize(Policy = "PodeCriarProduto")]
        [Route("painel/produtos/novo")]
        public IActionResult Criar()
        {
            var vm = new ProdutoCrudVm { ListaCategorias = GetCategorias() };
            return View(vm);
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarProduto")]
        [Route("painel/produtos/novo")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(ProdutoCrudVm vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    vm.ListaCategorias = GetCategorias();
                    return View(vm);
                }

                var request = new CreateProdutoRequest
                {
                    Nome = vm.Nome ?? string.Empty,
                    Descricao = vm.Descricao ?? string.Empty,
                    Preco = vm.Preco,
                    Custo = vm.Custo,
                    Estoque = vm.Estoque,
                    Categoria = vm.CategoriaId.ToString(), // Adaptado para o que a API espera
                    Beneficios = vm.BeneficiosInput?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(b => b.Trim()).ToList() ?? []
                };

                var criado = await _apiClient.CreateProdutoAsync(request);

                // Upload de imagem se houver
                if (vm.ImagensUpload != null && vm.ImagensUpload.Any())
                {
                    foreach (var file in vm.ImagensUpload)
                    {
                        using var stream = file.OpenReadStream();
                        await _apiClient.UploadProdutoImageAsync(criado.Id, stream, file.FileName);
                    }
                }

                await _auditService.AddAsync(new LogAuditoria
                {
                    UserName = User.Identity?.Name,
                    Action = "create_product",
                    Resource = "Produto",
                    Details = criado.Nome
                });

                TempData["Ok"] = "Produto cadastrado com sucesso.";
                return RedirectToAction(nameof(Gerenciar));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao salvar: {ex.Message}";
                vm.ListaCategorias = GetCategorias();
                return View(vm);
            }
        }

        [HttpGet]
        [Authorize(Policy = "PodeEditarProduto")]
        [Route("painel/produtos/editar/{id}")]
        public async Task<IActionResult> Editar(int id)
        {
            var produto = await _apiClient.GetProdutoByIdAsync(id);
            if (produto == null) return NotFound();

            var vm = new ProdutoCrudVm
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                ImagemPrincipal = produto.ImagemUrl,
                Preco = produto.Preco,
                PrecoPix = produto.PrecoPix,
                Estoque = produto.Estoque,
                ListaCategorias = GetCategorias(),
                BeneficiosInput = string.Join(", ", produto.Beneficios)
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarProduto")]
        [Route("painel/produtos/editar/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ProdutoCrudVm vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    vm.ListaCategorias = GetCategorias();
                    return View(vm);
                }

                var request = new UpdateProdutoRequest
                {
                    Nome = vm.Nome ?? string.Empty,
                    Descricao = vm.Descricao ?? string.Empty,
                    Preco = vm.Preco,
                    Custo = vm.Custo,
                    Estoque = vm.Estoque,
                    Categoria = vm.CategoriaId.ToString(),
                    Beneficios = vm.BeneficiosInput?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(b => b.Trim()).ToList() ?? []
                };

                var ok = await _apiClient.UpdateProdutoAsync(id, request);
                if (!ok) return NotFound();

                if (vm.ImagensUpload != null && vm.ImagensUpload.Any())
                {
                    foreach (var file in vm.ImagensUpload)
                    {
                        using var stream = file.OpenReadStream();
                        await _apiClient.UploadProdutoImageAsync(id, stream, file.FileName);
                    }
                }

                await _auditService.AddAsync(new LogAuditoria
                {
                    UserName = User.Identity?.Name,
                    Action = "update_product",
                    Resource = "Produto",
                    Details = vm.Nome
                });

                TempData["Ok"] = "Produto atualizado com sucesso.";
                return RedirectToAction(nameof(Gerenciar));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar: {ex.Message}";
                vm.ListaCategorias = GetCategorias();
                return View(vm);
            }
        }

        [HttpGet]
        [Authorize(Policy = "PodeExcluirProduto")]
        [Route("painel/produtos/remover/{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            var produto = await _apiClient.GetProdutoByIdAsync(id);
            if (produto == null) return NotFound();
            ViewBag.Id = id;
            ViewBag.Nome = produto.Nome;
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "PodeExcluirProduto")]
        [Route("painel/produtos/remover/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverConfirmado(int id)
        {
            var ok = await _apiClient.DeleteProdutoAsync(id);
            if (!ok) return NotFound();

            await _auditService.AddAsync(new LogAuditoria
            {
                UserName = User.Identity?.Name,
                Action = "delete_product",
                Resource = "Produto",
                Details = id.ToString()
            });

            TempData["Ok"] = "Produto removido.";
            return RedirectToAction(nameof(Gerenciar));
        }

        private IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetCategorias()
        {
            return new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new("Whey Protein", "1"),
                new("Creatina", "2"),
                new("Pré-Treino", "3"),
                new("Barras Proteicas", "4"),
                new("Hipercalóricos", "5"),
                new("Termogênicos", "6")
            };
        }
    }
}
