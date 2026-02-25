using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Application.Interfaces;

namespace AlphaEssence.Infrastructure.Repositories
{
    /// <summary>Repositório de produtos conectado ao EF Core.</summary>
    public class EfProdutoRepository : IProdutoRepository
    {
        private readonly AlphaEssenceContext _context;
        public EfProdutoRepository(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> ListarAsync()
        {
            return await _context.Produtos
                .Include(x => x.Categoria)
                .Include(x => x.Marca)
                .Include(x => x.Imagens)
                .ToListAsync();
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            return await _context.Produtos
                .Include(x => x.Categoria)
                .Include(x => x.Marca)
                .Include(x => x.Imagens)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Produto> CriarAsync(Produto novo)
        {
            _context.Produtos.Add(novo);
            await _context.SaveChangesAsync();
            return novo;
        }

        public async Task<bool> AtualizarAsync(Produto produto)
        {
            var existing = await _context.Produtos
                .Include(p => p.Imagens)
                .FirstOrDefaultAsync(p => p.Id == produto.Id);
                
            if (existing == null) return false;

            existing.Nome = produto.Nome;
            existing.Descricao = produto.Descricao;
            existing.Preco = produto.Preco;
            existing.Custo = produto.Custo;
            existing.Estoque = produto.Estoque;
            existing.ImagemPrincipal = produto.ImagemPrincipal;
            existing.Beneficios = produto.Beneficios;
            existing.Peso = produto.Peso;
            existing.Sabor = produto.Sabor;
            existing.CategoriaId = produto.CategoriaId;
            existing.MarcaId = produto.MarcaId;

            if (produto.Imagens != null && produto.Imagens.Any())
            {
                foreach (var img in produto.Imagens)
                {
                    if (img.Id == 0)
                    {
                        existing.Imagens.Add(img);
                    }
                }
            }

            _context.Produtos.Update(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var existing = await _context.Produtos.FindAsync(id);
            if (existing == null) return false;
            
            _context.Produtos.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoverImagemAsync(int id)
        {
            var img = await _context.ProdutoImagens.FindAsync(id);
            if (img == null) return false;
            
            _context.ProdutoImagens.Remove(img);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
