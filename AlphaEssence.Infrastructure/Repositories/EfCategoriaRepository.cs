using AlphaEssence.Domain.Entities;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Infrastructure.Repositories;

public class EfCategoriaRepository : ICategoriaRepository
{
    private readonly AlphaEssenceContext _context;

    public EfCategoriaRepository(AlphaEssenceContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Categoria>> ListarTodasAsync()
    {
        return await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<Categoria?> ObterPorIdAsync(int id)
    {
        return await _context.Categorias.FindAsync(id);
    }

    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task<bool> AtualizarAsync(Categoria categoria)
    {
        var existing = await _context.Categorias.FindAsync(categoria.Id);
        if (existing == null) return false;

        existing.Nome = categoria.Nome;
        existing.Descricao = categoria.Descricao;
        existing.Imagem = categoria.Imagem;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var existing = await _context.Categorias.FindAsync(id);
        if (existing == null) return false;

        _context.Categorias.Remove(existing);
        return await _context.SaveChangesAsync() > 0;
    }
}
