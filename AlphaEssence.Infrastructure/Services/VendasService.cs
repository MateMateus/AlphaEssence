using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Infrastructure.Services;

public class VendasService : IVendasService
{
    private readonly AlphaEssenceContext _context;

    public VendasService(AlphaEssenceContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryStatDto>> ObterEstatisticasPorCategoriaAsync()
    {
        return await _context.Produtos
            .Include(s => s.Categoria)
            .GroupBy(s => s.Categoria != null ? s.Categoria.Nome : "Sem Categoria")
            .Select(g => new CategoryStatDto
            {
                Categoria = g.Key,
                Qty = g.Count()
            })
            .ToListAsync();
    }

    public async Task<List<SaleStatDto>> ObterEstatisticasVendasAsync(string period)
    {
        // Use UTC for querying to avoid EF Core offset translation issues
        // but manually translate limits to UTC-3 for UI bucketing. 
        var timeLocale = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeLocale);
        var nowDayLocal = nowLocal.Date;
        
        var pedidos = await _context.Pedidos
            .Include(p => p.Itens)
            .ToListAsync();

        var produtoIds = pedidos.SelectMany(p => p.Itens).Select(i => i.ProdutoId).Distinct().ToList();
        var custos = await _context.Produtos
            .Where(s => produtoIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Custo);

        var result = new List<SaleStatDto>();

        if (period.Equals("Dia", StringComparison.OrdinalIgnoreCase))
        {
            // Only orders where local time equals today's local date
            var pedidosHoje = pedidos.Where(p => 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Date == nowDayLocal
            ).ToList();

            for (int h = 0; h <= 23; h++)
            {
                var itensHora = pedidosHoje
                    .Where(p => TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Hour == h)
                    .SelectMany(p => p.Itens)
                    .ToList();

                decimal vendas = itensHora.Sum(i => i.PrecoUnitario * i.Quantidade);
                decimal custo = itensHora.Sum(i => custos.GetValueOrDefault(i.ProdutoId) * i.Quantidade);

                result.Add(new SaleStatDto
                {
                    Label = $"{h:D2}h",
                    Vendas = vendas,
                    Custo = custo,
                    Period = h
                });
            }
        }
        else if (period.Equals("Mes", StringComparison.OrdinalIgnoreCase))
        {
            var pedidosMes = pedidos
                .Where(p => 
                    TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Year == nowLocal.Year && 
                    TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Month == nowLocal.Month)
                .ToList();

            int days = DateTime.DaysInMonth(nowLocal.Year, nowLocal.Month);
            for (int d = 1; d <= days; d++)
            {
                var itensDia = pedidosMes
                    .Where(p => TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Day == d)
                    .SelectMany(p => p.Itens)
                    .ToList();

                decimal vendas = itensDia.Sum(i => i.PrecoUnitario * i.Quantidade);
                decimal custo = itensDia.Sum(i => custos.GetValueOrDefault(i.ProdutoId) * i.Quantidade);

                result.Add(new SaleStatDto
                {
                    Label = d.ToString("D2"),
                    Vendas = vendas,
                    Custo = custo,
                    Period = d
                });
            }
        }
        else if (period.Equals("Ano", StringComparison.OrdinalIgnoreCase))
        {
            var pedidosAno = pedidos
                .Where(p => TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Year == nowLocal.Year)
                .ToList();

            for (int m = 1; m <= 12; m++)
            {
                var itensMes = pedidosAno
                    .Where(p => TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Month == m)
                    .SelectMany(p => p.Itens)
                    .ToList();

                decimal vendas = itensMes.Sum(i => i.PrecoUnitario * i.Quantidade);
                decimal custo = itensMes.Sum(i => custos.GetValueOrDefault(i.ProdutoId) * i.Quantidade);

                string[] meses = ["", "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez"];

                result.Add(new SaleStatDto
                {
                    Label = meses[m],
                    Vendas = vendas,
                    Custo = custo,
                    Period = m
                });
            }
        }

        return result;
    }

    public async Task<List<VendaDetalhadaDto>> ObterVendasDetalhadasAsync(string period, string label)
    {
        var timeLocale = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeLocale);
        
        var query = _context.Pedidos
            .Include(p => p.Itens)
            .Where(p => p.Status != "Cancelado");

        var allPedidos = await query.ToListAsync();
        
        // Filter by label logic (mirrored from RelatoriosController)
        IEnumerable<Domain.Entities.Pedido> filtered;
        
        if (period.Equals("Dia", StringComparison.OrdinalIgnoreCase))
        {
            int hora = int.Parse(label.Replace("h", ""));
            filtered = allPedidos.Where(p => 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Date == nowLocal.Date && 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Hour == hora);
        }
        else if (period.Equals("Mes", StringComparison.OrdinalIgnoreCase))
        {
            int dia = int.Parse(label);
            filtered = allPedidos.Where(p => 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Year == nowLocal.Year && 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Month == nowLocal.Month && 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Day == dia);
        }
        else if (period.Equals("Ano", StringComparison.OrdinalIgnoreCase))
        {
            var meses = System.Globalization.DateTimeFormatInfo.CurrentInfo.AbbreviatedMonthNames;
            int mes = Array.IndexOf(meses, label) + 1;
            filtered = allPedidos.Where(p => 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Year == nowLocal.Year && 
                TimeZoneInfo.ConvertTimeFromUtc(p.DataPedido, timeLocale).Month == mes);
        }
        else
        {
            filtered = Enumerable.Empty<Domain.Entities.Pedido>();
        }

        var prodIds = filtered.SelectMany(p => p.Itens).Select(i => i.ProdutoId).Distinct().ToList();
        var produtos = await _context.Produtos.Where(p => prodIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
        
        var userIds = filtered.Select(p => p.UserId).Where(uid => !string.IsNullOrEmpty(uid)).Distinct().ToList();
        var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

        return filtered.Select(p => {
            var userInfo = users.TryGetValue(p.UserId, out var usr) ? usr : null;
            var dto = new VendaDetalhadaDto
            {
                PedidoId = p.Id,
                DataPedido = p.DataPedido,
                NomeUsuario = userInfo?.UserName ?? "Usuário Desconhecido",
                EmailUsuario = userInfo?.Email ?? "",
                TotalPedido = p.Total,
                Itens = p.Itens.Select(item => {
                    decimal custoUnit = produtos.TryGetValue(item.ProdutoId, out var prod) ? prod.Custo : 0;
                    return new VendaItemDetalheDto
                    {
                        NomeProduto = item.NomeProduto,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = item.PrecoUnitario,
                        CustoUnitario = custoUnit,
                        SubtotalVenda = item.PrecoUnitario * item.Quantidade,
                        SubtotalCusto = custoUnit * item.Quantidade,
                        LucroItem = (item.PrecoUnitario - custoUnit) * item.Quantidade
                    };
                }).ToList()
            };
            dto.CustoPedido = dto.Itens.Sum(i => i.SubtotalCusto);
            dto.LucroPedido = dto.TotalPedido - dto.CustoPedido;
            return dto;
        }).ToList();
    }
}
