using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IReopsitory
{
    public interface IBasketRepository
    {
        Task<Basket> GetBasketWithItem(Guid buyerId);
        Task AddBasketAsync(Basket basket);
        void UpdateBasket(Basket basket);
        void RemoveBasketItems(List<BasketItem> items);
        Task SaveAsync(Basket basket);
    }
}
