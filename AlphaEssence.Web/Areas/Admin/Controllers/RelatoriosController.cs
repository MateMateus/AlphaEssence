using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Web.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarRelatorios")]
    [Route("painel/relatorios")]
    [Area("Admin")]
    public class RelatoriosController : Controller
    {
        private readonly IApiClient _apiClient;

        public RelatoriosController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet("financeiro")]
        public async Task<IActionResult> Financeiro(string periodo = "Dia")
        {
            var stats = await _apiClient.GetVendasStatsAsync(periodo);
            
            var vm = new RelatorioFinanceiroVm 
            { 
                Periodo = periodo,
                Labels = stats.Select(s => s.Label).ToList(),
                DadosVendas = stats.Select(s => s.Vendas).ToList(),
                DadosCusto = stats.Select(s => s.Custo).ToList(),
                DadosLucro = stats.Select(s => s.Vendas - s.Custo).ToList(),
                TotalLucroPeriodo = stats.Sum(s => s.Vendas - s.Custo)
            };

            return View(vm);
        }

        [HttpGet("detalhe-periodo")]
        public async Task<IActionResult> DetalhePeriodo(string periodo, string label)
        {
            var vendas = await _apiClient.GetVendasDetalhadasAsync(periodo, label);

            var vm = new RelatorioDetalhePeriodoVm 
            { 
                Periodo = periodo, 
                Label = label,
                DescricaoPeriodo = BuildDescricao(periodo, label),
                Pedidos = vendas.Select(v => new PedidoDetalheVm
                {
                    PedidoId = v.PedidoId,
                    DataPedido = v.DataPedido,
                    NomeUsuario = v.NomeUsuario,
                    EmailUsuario = v.EmailUsuario,
                    TotalPedido = v.TotalPedido,
                    CustoPedido = v.CustoPedido,
                    LucroPedido = v.LucroPedido,
                    Itens = v.Itens.Select(i => new ItemDetalheVm
                    {
                        NomeProduto = i.NomeProduto,
                        Quantidade = i.Quantidade,
                        PrecoUnitario = i.PrecoUnitario,
                        CustoUnitario = i.CustoUnitario,
                        SubtotalVenda = i.SubtotalVenda,
                        SubtotalCusto = i.SubtotalCusto,
                        LucroItem = i.LucroItem
                    }).ToList()
                }).ToList()
            };

            vm.TotalVendas = vm.Pedidos.Sum(p => p.TotalPedido);
            vm.TotalCusto = vm.Pedidos.Sum(p => p.CustoPedido);
            vm.TotalLucro = vm.TotalVendas - vm.TotalCusto;
            
            return View(vm);
        }

        private string BuildDescricao(string periodo, string label)
        {
            var now = DateTime.Now;
            if (periodo == "Dia") return $"{now:dd 'de' MMMM 'de' yyyy} - {label}";
            if (periodo == "Mes") return $"{label} de {now:MMMM 'de' yyyy}";
            if (periodo == "Ano") return $"{label} de {now.Year}";
            return label;
        }
    }
}
