using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AlphaEssence.Web.Models
{
    public class ProdutoCrudVm
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string? Nome { get; set; }

        [StringLength(1000)]
        public string? Descricao { get; set; }

        [StringLength(300)]
        public string? ImagemPrincipal { get; set; }

        [Range(0, 99999)]
        public decimal Preco { get; set; }

        [Range(0, 99999)]
        public decimal PrecoPix { get; set; }

        [Range(0, 99999)]
        [Display(Name = "Custo do Produto")]
        public decimal Custo { get; set; }

        [Range(0, 99999)]
        [Display(Name = "Estoque")]
        public int Estoque { get; set; }

        [StringLength(100)]
        public string? TextoParcelas { get; set; }

        public string? BeneficiosInput { get; set; }

        [Display(Name = "Categoria (ID)")]
        [Required(ErrorMessage = "Selecione uma categoria")]
        public int CategoriaId { get; set; }

        public IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? ListaCategorias { get; set; }

        public List<IFormFile>? ImagensUpload { get; set; }

        public List<ProdutoImagemViewModel>? Imagens { get; set; }
    }
}

