using E_Commerce.Application.Interface.IReopsitory;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        // Task<Order?> GetOrderWithItemsAsync(Guid orderId, Guid buyerId);
        // Task UpdateAsync(Order order);
        private readonly ApplicationDbContext _db;
        public PaymentRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<Order?> GetOrderWithItemsAsync(Guid orderId, Guid buyerId)
        {
            return await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.BuyerId == buyerId);
        }
        public void Update(Order order)
        {
            _db.Orders.Update(order);
        }
        public async Task Save(Order order)
        {
            await _db.SaveChangesAsync();
        }
    }
}
