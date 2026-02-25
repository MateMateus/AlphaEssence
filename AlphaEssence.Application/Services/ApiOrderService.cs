using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;

namespace AlphaEssence.Application.Services
{
    public class ApiOrderService : IOrderService
    {
        private readonly IApiClient _apiClient;

        public ApiOrderService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task AddAsync(OrderRecord order)
        {
            var request = new CriarPedidoRequest
            {
                Endereco = order.Endereco,
                Numero = order.Numero,
                Cep = order.Cep,
                Cidade = order.Cidade,
                Estado = order.Estado,
                MetodoPagamento = order.MetodoPagamento,
                Itens = order.Items.Select(i => new PedidoItemRequest
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade
                }).ToList()
            };

            var response = await _apiClient.CreatePedidoAsync(request);
            if (response != null)
            {
                order.Id = response.Id;
            }
        }

        public async Task<IReadOnlyList<OrderRecord>> GetByUserAsync(string userId)
        {
            var pedidos = await _apiClient.GetPedidosAsync();
            
            // Note: The API currently filters by logged user in GetPedidosAsync.
            // We map to OrderRecord for compatibility with the existing Views.
            return pedidos.Select(p => new OrderRecord
            {
                Id = p.Id,
                UserId = userId,
                Timestamp = p.DataPedido,
                Total = p.Total,
                Endereco = p.Endereco, // API returns formatted string, might need adjustment if View expects components
                MetodoPagamento = p.MetodoPagamento,
                Items = p.Itens.Select(i => new OrderItem
                {
                    ProdutoId = i.ProdutoId,
                    Nome = i.NomeProduto,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList()
            }).ToList();
        }
    }
}
