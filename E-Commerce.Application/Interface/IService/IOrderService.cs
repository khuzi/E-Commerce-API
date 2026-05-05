using E_Commerce.Application.Features.OrderDTO;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IService
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(Guid buyerId,CreateOrderDto dto);
        Task<OrderDto> GetOrderWithItemAsync(Guid orderId, Guid buyerId);
        Task<List<OrderDto>> GetOrdersByBuyerAsync(Guid buyerId);
        Task<List<OrderDto>> GetAllOrdersForAdminAsync();
        Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
    }
}
