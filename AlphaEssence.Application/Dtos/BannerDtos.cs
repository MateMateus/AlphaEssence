using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Application.Dtos;

public class BannerResponse
{
    public int Id { get; set; }
    public string DesktopImageUrl { get; set; } = string.Empty;
    public string MobileImageUrl { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public bool Ativo { get; set; }
    public string? UrlRedirecionamento { get; set; }
}

public class CriarBannerRequest
{
    public int Ordem { get; set; }
    public bool Ativo { get; set; }
    public string? UrlRedirecionamento { get; set; }
    public string? DesktopImageUrl { get; set; }
    public string? MobileImageUrl { get; set; }
}

public class AtualizarBannerRequest : CriarBannerRequest
{
    public int Id { get; set; }
}
