using E_Commerce.Application.Features.BasketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IService
{
    public interface IBasketService
    {
        Task<BasketDto> GetBasketAsync(Guid buyerId);
        Task<BasketDto> AddItemToBasketAsync(Guid buyerId, Guid productId, int quantity);
        Task<BasketDto> RemoveItemFromBasketAsync(Guid buyerid, Guid productId, int quantity);
    }
}
