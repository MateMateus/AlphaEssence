using AlphaEssence.Application.Dtos;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AlphaEssence.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class BannersController : ControllerBase
{
    private readonly AlphaEssenceContext _context;

    public BannersController(AlphaEssenceContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var banners = await _context.Banners
            .OrderBy(b => b.Ordem)
            .Select(b => MapToResponse(b))
            .ToListAsync();
        return Ok(banners);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner == null) return NotFound();
        return Ok(MapToResponse(banner));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create([FromBody] CriarBannerRequest request)
    {
        var banner = new Banner
        {
            Ordem = request.Ordem,
            Ativo = request.Ativo,
            UrlRedirecionamento = request.UrlRedirecionamento,
            DesktopImageUrl = request.DesktopImageUrl ?? "/img/placeholder.jpg",
            MobileImageUrl = request.MobileImageUrl ?? "/img/placeholder.jpg"
        };

        _context.Banners.Add(banner);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = banner.Id }, MapToResponse(banner));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Update(int id, [FromBody] AtualizarBannerRequest request)
    {
        if (id != request.Id) return BadRequest();

        var banner = await _context.Banners.FindAsync(id);
        if (banner == null) return NotFound();

        banner.Ordem = request.Ordem;
        banner.Ativo = request.Ativo;
        banner.UrlRedirecionamento = request.UrlRedirecionamento;
        if (!string.IsNullOrEmpty(request.DesktopImageUrl)) banner.DesktopImageUrl = request.DesktopImageUrl;
        if (!string.IsNullOrEmpty(request.MobileImageUrl)) banner.MobileImageUrl = request.MobileImageUrl;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner == null) return NotFound();

        _context.Banners.Remove(banner);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/images")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> UploadImages(int id, IFormFile? desktopFile, IFormFile? mobileFile)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner == null) return NotFound();

        if (desktopFile != null)
        {
            banner.DesktopImageUrl = await SaveFile(desktopFile);
        }

        if (mobileFile != null)
        {
            banner.MobileImageUrl = await SaveFile(mobileFile);
        }

        await _context.SaveChangesAsync();
        return Ok(MapToResponse(banner));
    }

    private async Task<string> SaveFile(IFormFile file)
    {
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "BANNER", "Dynamic");
        
        if (!Directory.Exists(Path.GetDirectoryName(path))) 
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        
        using (var stream = new FileStream(path, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        
        return $"/img/BANNER/Dynamic/{fileName}";
    }

    private static BannerResponse MapToResponse(Banner b) => new()
    {
        Id = b.Id,
        DesktopImageUrl = b.DesktopImageUrl,
        MobileImageUrl = b.MobileImageUrl,
        Ordem = b.Ordem,
        Ativo = b.Ativo,
        UrlRedirecionamento = b.UrlRedirecionamento
    };
}
