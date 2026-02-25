using System;

namespace AlphaEssence.Domain.Entities
{
    public class ProdutoImagem
    {
        public int Id { get; set; }

        public int ProdutoId { get; set; }

        public Produto Produto { get; set; } = null!;

        public byte[] Dados { get; set; } = Array.Empty<byte>();

        public string ContentType { get; set; } = "image/jpeg";
    }
}
