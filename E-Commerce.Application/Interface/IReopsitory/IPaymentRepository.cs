using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IReopsitory
{
    public interface IPaymentRepository
    {
        Task<Order?> GetOrderWithItemsAsync(Guid orderId, Guid buyerId);
        void Update(Order order);
        Task Save(Order order);
    }
}
