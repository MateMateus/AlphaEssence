using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace AlphaEssence.Web.Areas.Admin.Controllers;

[Authorize(Policy = "PodeVisualizarCategoria")]
[Area("Admin")]
public class CategoriaController : Controller
{
    private readonly IApiClient _apiClient;

    public CategoriaController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        var categorias = await _apiClient.GetCategoriasPainelAsync();
        return View(categorias);
    }

    [HttpGet]
    [Authorize(Policy = "PodeCriarCategoria")]
    public IActionResult Criar()
    {
        return View(new PainelCategoriaDto());
    }

    [HttpPost]
    [Authorize(Policy = "PodeCriarCategoria")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(PainelCategoriaDto categoria, IFormFile? imagemFile)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome))
        {
            ModelState.AddModelError("Nome", "O nome é obrigatório.");
            return View(categoria);
        }

        if (ModelState.IsValid)
        {
            var criada = await _apiClient.CreateCategoriaAsync(categoria);
            if (criada != null)
            {
                if (imagemFile != null && imagemFile.Length > 0)
                {
                    await _apiClient.UploadCategoriaImageAsync(criada.Id, imagemFile.OpenReadStream(), imagemFile.FileName);
                }
                TempData["Sucesso"] = "Categoria criada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Erro ao criar categoria na API.");
        }

        return View(categoria);
    }

    [HttpGet]
    [Authorize(Policy = "PodeEditarCategoria")]
    public async Task<IActionResult> Editar(int id)
    {
        var categoria = await _apiClient.GetCategoriaByIdAsync(id);
        if (categoria == null) return NotFound();
        return View(categoria);
    }

    [HttpPost]
    [Authorize(Policy = "PodeEditarCategoria")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, PainelCategoriaDto categoria, IFormFile? imagemFile)
    {
        if (id != categoria.Id) return NotFound();

        if (string.IsNullOrWhiteSpace(categoria.Nome))
        {
            ModelState.AddModelError("Nome", "O nome é obrigatório.");
            return View(categoria);
        }

        if (ModelState.IsValid)
        {
            var ok = await _apiClient.UpdateCategoriaAsync(id, categoria);
            if (ok)
            {
                if (imagemFile != null && imagemFile.Length > 0)
                {
                    await _apiClient.UploadCategoriaImageAsync(id, imagemFile.OpenReadStream(), imagemFile.FileName);
                }
                TempData["Sucesso"] = "Categoria atualizada!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Erro ao atualizar categoria na API.");
        }

        return View(categoria);
    }

    [HttpPost]
    [Authorize(Policy = "PodeExcluirCategoria")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var ok = await _apiClient.DeleteCategoriaAsync(id);
        if (!ok)
        {
            TempData["Erro"] = "Não foi possível excluir a categoria. Verifique se existem produtos vinculados.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Sucesso"] = "Categoria excluída!";
        return RedirectToAction(nameof(Index));
    }
}
