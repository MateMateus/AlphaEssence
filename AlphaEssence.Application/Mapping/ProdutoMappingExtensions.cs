using System.Linq;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Mapping
{
    /// <summary>
    /// Extensões de mapeamento entre Produto do domínio e DTOs da camada de Aplicação.
    /// </summary>
    public static class ProdutoMappingExtensions
    {
        /// <summary>
        /// Converte uma entidade de domínio <see cref="Produto"/> para <see cref="ProdutoDto"/>.
        /// </summary>
        /// <param name="p">Produto do domínio.</param>
        /// <returns>DTO equivalente para transporte entre camadas.</returns>
        public static ProdutoDto ToDto(this Produto p)
        {
            if (p == null) throw new System.ArgumentNullException(nameof(p));

            return new ProdutoDto
            {
                Id = p.Id,
                Nome = p.Nome,
                ImagemUrl = p.ImagemPrincipal,
                Descricao = p.Descricao ?? string.Empty,
                Preco = p.Preco,
                TextoParcelas = $"Até 3x de R$ {(p.Preco / 3):N2}",
                PrecoPix = p.PrecoPix,
                Avaliacao = 5,

                Categoria = p.Categoria?.Nome ?? "Geral",
                Beneficios = !string.IsNullOrWhiteSpace(p.Beneficios)
                    ? p.Beneficios.Split(new[] { ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries).Select(b => b.Trim()).ToList()
                    : new System.Collections.Generic.List<string> { p.Sabor, p.Peso },
                Variacoes = new System.Collections.Generic.List<ProdutoVariacaoDto>
                {
                    new ProdutoVariacaoDto
                    {
                        Nome = p.Sabor,
                        Imagens = new System.Collections.Generic.List<string> { p.ImagemPrincipal }
                    }
                }
            };
        }

        /// <summary>
        /// Converte um <see cref="ProdutoDto"/> em uma entidade de domínio <see cref="Produto"/>.
        /// </summary>
        /// <param name="dto">DTO do produto.</param>
        /// <returns>Entidade de domínio equivalente.</returns>
        public static Produto ToDomain(this ProdutoDto dto)
        {
            if (dto == null) throw new System.ArgumentNullException(nameof(dto));

            return new Produto
            {
                Id = dto.Id,
                Nome = dto.Nome,
                ImagemPrincipal = dto.ImagemUrl,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                PrecoPix = System.Math.Round(dto.PrecoPix, 2),
                Custo = dto.Preco * 0.5m, // Valor padrão de custo se gerado a partir do DTO
                Estoque = 10,
                Peso = "1kg",
                Sabor = dto.Variacoes?.FirstOrDefault()?.Nome ?? "Padrão",
                Beneficios = string.Join(", ", dto.Beneficios),
                CategoriaId = 1, // Fix default ou mapear corretamente se tiver o ID
                MarcaId = 1
            };
        }
    }
}