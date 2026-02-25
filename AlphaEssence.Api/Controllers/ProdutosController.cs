using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoRepository _produtoService;

    public ProdutosController(IProdutoRepository produtoService)
    {
        _produtoService = produtoService;
    }

    /// <summary>Lista todos os produtos (público).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var produtos = await _produtoService.ListarAsync();
        var response = produtos.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>Obtém produto por ID (público).</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProdutoResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null)
            return NotFound(new { message = $"Produto {id} não encontrado." });

        return Ok(MapToResponse(produto));
    }

    [HttpGet("categoria/{nome}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), 200)]
    public async Task<IActionResult> GetByCategoria(string nome)
    {
        var todos = await _produtoService.ListarAsync();
        var filtrados = todos.Where(p =>
            p.Categoria?.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase) == true);
        return Ok(filtrados.Select(MapToResponse));
    }

    /// <summary>Cria um novo produto (Admin).</summary>
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ProdutoResponse), 201)]
    public async Task<IActionResult> Create([FromBody] CreateProdutoRequest request)
    {
        // Nota: O mapeamento de Categoria Nome -> ID deve ocorrer aqui ou no Repository
        // Para simplificar, assumimos que a Categoria existe ou usamos uma padrão
        var produto = new Produto
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            Preco = request.Preco,
            PrecoPix = request.Preco * 0.95m, // Regra de 5% de desconto
            Custo = request.Custo,
            ImagemPrincipal = request.ImagemUrl,
            Estoque = request.Estoque,
            Beneficios = string.Join(", ", request.Beneficios)
        };

        var criado = await _produtoService.CriarAsync(produto);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, MapToResponse(criado));
    }

    /// <summary>Atualiza um produto existente (Admin).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProdutoRequest request)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound(new { message = $"Produto {id} não encontrado." });

        produto.Nome = request.Nome;
        produto.Descricao = request.Descricao;
        produto.Preco = request.Preco;
        produto.PrecoPix = request.Preco * 0.95m;
        produto.Custo = request.Custo;
        produto.ImagemPrincipal = request.ImagemUrl;
        produto.Estoque = request.Estoque;
        produto.Beneficios = string.Join(", ", request.Beneficios);

        var ok = await _produtoService.AtualizarAsync(produto);
        if (!ok) return NotFound();

        return NoContent();
    }

    /// <summary>Remove um produto (Admin).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _produtoService.RemoverAsync(id);
        if (!ok) return NotFound(new { message = $"Produto {id} não encontrado." });
        return NoContent();
    }

    /// <summary>Upload de imagem do produto (Multipart).</summary>
    [HttpPost("{id:int}/imagem")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("Nenhum arquivo enviado.");

        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound();

        // Lógica de salvamento de arquivo (Simplificada para a arquitetura)
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "produtos", fileName);
        
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using (var stream = new FileStream(path, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        produto.ImagemPrincipal = $"/images/produtos/{fileName}";
        await _produtoService.AtualizarAsync(produto);

        return Ok(new { url = produto.ImagemPrincipal });
    }

    /// <summary>Atualiza o estoque de um produto (Admin/Painel).</summary>
    [HttpPatch("{id:int}/estoque")]
    [Authorize(Roles = "Administrador,Gerente")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound(new { message = $"Produto {id} não encontrado." });

        produto.Estoque += request.Delta;
        if (produto.Estoque < 0) produto.Estoque = 0; // Não permite estoque negativo

        var ok = await _produtoService.AtualizarAsync(produto);
        if (!ok) return BadRequest(new { message = "Erro ao persistir alteração de estoque." });

        return NoContent();
    }

    private static ProdutoResponse MapToResponse(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao ?? string.Empty,
        ImagemUrl = p.ImagemPrincipal,
        Preco = p.Preco,
        PrecoPix = p.PrecoPix,
        TextoParcelas = $"Até 3x de R$ {(p.Preco / 3):N2}",
        Avaliacao = 5,
        Categoria = p.Categoria?.Nome ?? "Geral",
        Estoque = p.Estoque,
        Beneficios = string.IsNullOrWhiteSpace(p.Beneficios) ? [] : p.Beneficios.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(b => b.Trim()).ToList()
    };
}

public class UpdateStockRequest { public int Delta { get; set; } }

