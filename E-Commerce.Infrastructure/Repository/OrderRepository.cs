using E_Commerce.Application.Features.OrderDTO;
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
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _db;
        public OrderRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        //  Task<List<Order>> GetAllOrdersAsync();
        //  Task AddAsync(Order order);
        //  Task UpdateAsync(Order order);

        public async Task<Order> GetById(Guid orderId)
        {
            return await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
        public async Task<Order> GetOrderWithItemAsync(Guid orderId, Guid buyerId)
        {
            return await _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.BuyerId == buyerId);
        }
        public async Task<List<Order>> GetOrdersByBuyerAsync(Guid buyerId)
        {
            return await _db.Orders
                .Where(o => o.BuyerId == buyerId)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .ToListAsync();  
        }
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }
        public void Add(Order order)
        {
            _db.Orders.Add(order);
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
