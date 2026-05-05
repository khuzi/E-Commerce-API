using E_Commerce.Application.Features.BasketDTO;
using E_Commerce.Application.Interface.IReopsitory;
using E_Commerce.Application.Interface.IService;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        public BasketService(IBasketRepository basketRepo, UserManager<ApplicationUser> userManager)
        {
            _basketRepo = basketRepo;
            _userManager = userManager;
        }
        public async Task<BasketDto> GetBasketAsync(Guid buyerId)
        {
            var basket = await _basketRepo.GetBasketWithItem(buyerId);

            if (basket == null)
            {
                return null;
            }

            return await MapToDto(basket);
        }
        public async Task<BasketDto> AddItemToBasketAsync(Guid buyerId , Guid productId , int quantity)
        {
            var existingBasket = await _basketRepo.GetBasketWithItem(buyerId);
           
            if (existingBasket == null)
            {
                existingBasket = new Basket { BuyerId = buyerId};

                await _basketRepo.AddBasketAsync(existingBasket);
                await _basketRepo.SaveAsync(existingBasket);
            }

            existingBasket.AddItem(productId, quantity);

            await _basketRepo.SaveAsync(existingBasket);

            existingBasket = await _basketRepo.GetBasketWithItem(buyerId);

            return await MapToDto(existingBasket);
        }

        public async Task<BasketDto> RemoveItemFromBasketAsync(Guid buyerid, Guid productId, int quantity)
        {
            var existingBasket = await _basketRepo.GetBasketWithItem(buyerid);

            if(existingBasket == null)
            {
                throw new Exception("Basket not found.");
            }
            else
            {
                existingBasket.RemoveItem(productId, quantity);
                await _basketRepo.SaveAsync(existingBasket);

                return await MapToDto(existingBasket);
            }
        }
        private async Task<BasketDto> MapToDto(Basket basket)
        {
            var user = await _userManager.FindByIdAsync(basket.BuyerId.ToString());
            return new BasketDto
            {
                Id = basket.Id,
                BuyerId = basket.BuyerId,
                BuyerName = user != null ? $"{user.FirstName} {user.LastName}" : "Unkown",
                BuyerEmail = user != null ? $"{user.Email}" : "Unknown Email.",
                Items = basket.Items.Select(item => new BasketItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name != null ? $"{item.Product.Name}" : "Unkown Product Name",
                    Price = item.Product.Price,
                    Quantity = item.Quantity
                }).ToList(),
            };
        }
    }
}
