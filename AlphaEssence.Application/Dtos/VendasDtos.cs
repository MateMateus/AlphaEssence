using System;
using System.Collections.Generic;

namespace AlphaEssence.Application.Dtos;

public class VendaDetalhadaDto
{
    public int PedidoId { get; set; }
    public DateTime DataPedido { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string EmailUsuario { get; set; } = string.Empty;
    public decimal TotalPedido { get; set; }
    public decimal CustoPedido { get; set; }
    public decimal LucroPedido { get; set; }
    public List<VendaItemDetalheDto> Itens { get; set; } = new();
}

public class VendaItemDetalheDto
{
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal CustoUnitario { get; set; }
    public decimal SubtotalVenda { get; set; }
    public decimal SubtotalCusto { get; set; }
    public decimal LucroItem { get; set; }
}

public class RelatorioDetalheRequest
{
    public string Periodo { get; set; } = "Mes";
    public string Label { get; set; } = string.Empty;
}
