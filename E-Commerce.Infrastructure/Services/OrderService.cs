using E_Commerce.Application.Exceptions;
using E_Commerce.Application.Features.OrderDTO;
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
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IBasketRepository _basketRepository;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        public OrderService(IOrderRepository orderRepo, IBasketRepository basketRepository, ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _orderRepo = orderRepo;
            _basketRepository = basketRepository;
            _userManager = userManager;
            _db = db;
        }
        public async Task<OrderDto> CreateOrderAsync(Guid buyerId,CreateOrderDto dto)
        {
            var basket = await _basketRepository.GetBasketWithItem(buyerId);

            if (basket == null || !basket.Items.Any())
            {
                throw new Exception("Basket not found or is empty.");
            }

            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                ShippingAddress shippingAddress = new ShippingAddress()
                {
                    FullName = dto.FullName,
                    City = dto.City,
                    Country = dto.Country,
                    State = dto.State,
                    Street = dto.Street,
                    ZipCode = dto.ZipCode
                };

                var order = new Order()
                {
                    BuyerId = buyerId,
                    CreatedAt = DateTime.UtcNow,
                    ShippingAddress = shippingAddress,
                    OrderItems = new List<OrderItem>()
                };

                foreach (var item in basket.Items)
                {
                    var product = item.Product;

                    if (product == null)
                    {
                        throw new Exception("Product not found.");
                    }

                    if (product.Quantity < item.Quantity)
                    {
                        throw new Exception($"'{product.Name}' is out of stock.");
                    }

                    order.OrderItems.Add(new OrderItem()
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price
                    });

                    product.Quantity -= item.Quantity;
                }

                _orderRepo.Add(order);
                _basketRepository.RemoveBasketItems(basket.Items); // Remove all basket item from database after order is placed.
                await _orderRepo.Save(order);

                await transaction.CommitAsync();

                var savedOrder = await _orderRepo.GetOrderWithItemAsync(order.Id, buyerId);
                
                if (savedOrder == null)
                {
                    throw new Exception("Order was saved but could not be retrieved.");
                }

                return await MapToDto(savedOrder);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<OrderDto> GetOrderWithItemAsync(Guid orderId, Guid buyerId)
        {
            var order = await _orderRepo.GetOrderWithItemAsync(orderId, buyerId);

            if (order == null)
            {
                throw new Exception("Order not found.");
            }
            else
            {
                return await MapToDto(order);
            }
        }
        public async Task<List<OrderDto>> GetOrdersByBuyerAsync(Guid buyerId)
        {
            var order = await _orderRepo.GetOrdersByBuyerAsync(buyerId);
            
            var orderList = new List<OrderDto>();
            
            foreach (var o in order)
            {
                orderList.Add(await MapToDto(o));
            }
            
            return orderList;
        }
        public async Task<List<OrderDto>> GetAllOrdersForAdminAsync()
        {
            var orders = await _orderRepo.GetAllOrdersAsync();

            var orderList = new List<OrderDto>();
            
            foreach (var o in orders)
            {
                orderList.Add(await MapToDto(o));
            }

            return orderList;
        }
        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status)
        {
            var order = await _orderRepo.GetById(orderId);

            if (order == null)
            {
                return false;
            }
            else
            {
                order.OrderStatus = status;

                _orderRepo.Update(order);
                await _orderRepo.Save(order);

                return true;
            }
        }
        private  async Task<OrderDto> MapToDto(Order order)
        {
            var user = await _userManager.FindByIdAsync(order.BuyerId.ToString());
            return new OrderDto
            {
                Id = order.Id,
                BuyerId = order.BuyerId,
                BuyerName = user != null ? $"{user.FirstName} {user.LastName}" : "UnKnown",
                BuyerEmail = user != null ? $"{user.Email}" : "UnKnown",
                CreatedAt = order.CreatedAt,
                OrderStatus = order.OrderStatus.ToString(),
                ShippingAddress = order.ShippingAddress,
                OrderItems = order.OrderItems.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name != null ? $"{i.Product.Name}" : "Product is unknown.",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                }).ToList(),
                
            };
        }
        
    }
}
