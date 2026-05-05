using E_Commerce.Application.Features.OrderDTO;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IReopsitory
{
    public interface IOrderRepository
    {
        Task<Order?> GetById(Guid orderId);
        Task<Order?> GetOrderWithItemAsync(Guid orderId, Guid buyerId);
        Task<List<Order>> GetOrdersByBuyerAsync(Guid buyerId);
        Task<List<Order>> GetAllOrdersAsync(); // Admin walay kay liye\
        void Add(Order order);
        void Update(Order order);
        Task Save(Order order);
    }
}
