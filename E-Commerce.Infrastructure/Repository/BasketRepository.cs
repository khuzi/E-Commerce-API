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
    public class BasketRepository : IBasketRepository
    {
        private readonly ApplicationDbContext _db;
        public BasketRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<Basket> GetBasketWithItem(Guid buyerId)
        {
            return await _db.Baskets
                .Include(b => b.Items)
                .ThenInclude(b => b.Product)
                .FirstOrDefaultAsync(b => b.BuyerId == buyerId);
        }
        public async Task AddBasketAsync(Basket basket)
        {
            await _db.Baskets.AddAsync(basket);
        }
        public void UpdateBasket(Basket basket)
        {
            _db.Baskets.Update(basket);
        }
        public void RemoveBasketItems(List<BasketItem> basketItems)
        {
            _db.BasketItems.RemoveRange(basketItems);
        }
        public async Task SaveAsync(Basket basket)
        {
            await _db.SaveChangesAsync();
        }
    }
}
