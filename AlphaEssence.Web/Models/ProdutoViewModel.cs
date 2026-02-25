namespace AlphaEssence.Web.Models
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string ImagemUrl { get; set; } = string.Empty;

        // O PULO DO GATO: Aqui a Categoria e Marca podem vir como string ou objeto do JSON
        public string Categoria { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;

        // Propriedades do Refactoring (Suplementos -> Produtos)
        public decimal Custo { get; set; }
        public int Estoque { get; set; }
        public string Peso { get; set; } = string.Empty;
        public string Sabor { get; set; } = string.Empty;
        public List<string> Beneficios { get; set; } = new List<string>();
        public string ImagemPrincipal { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public int MarcaId { get; set; }
        public List<ProdutoImagemViewModel> Imagens { get; set; } = new List<ProdutoImagemViewModel>();

        // Propriedades de apresentação da vitrine
        public int Avaliacao { get; set; } = 5;
        public decimal PrecoPix => Preco * 0.95m;
        public string TextoParcelas => $"Até 3x de R$ {(Preco / 3):N2}";
    }

    public class ProdutoImagemViewModel
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}