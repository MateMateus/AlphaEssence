namespace AlphaEssence.Domain.Entities
{
    /// <summary>Marca de Produtos/produtos para filtros e relatórios.</summary>
    public class Marca
    {
        /// <summary>Identificador único da marca.</summary>
        public int Id { get; set; }

        /// <summary>Nome comercial da marca (ex.: "AlphaEssence").</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Relacionamento 1:N com Produtos produzidos pela marca.</summary>
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
