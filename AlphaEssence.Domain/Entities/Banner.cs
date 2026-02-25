namespace AlphaEssence.Domain.Entities
{
    public class Banner
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string DesktopImageUrl { get; set; } = string.Empty;

        public string MobileImageUrl { get; set; } = string.Empty;

        public int Ordem { get; set; }

        public bool Ativo { get; set; } = true;

        public string? UrlRedirecionamento { get; set; }
    }
}
