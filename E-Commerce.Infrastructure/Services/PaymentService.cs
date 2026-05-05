using E_Commerce.Application.Features.PaymentDto;
using E_Commerce.Application.Interface;
using E_Commerce.Application.Interface.IReopsitory;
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
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        public PaymentService(IPaymentRepository paymentRepo , UserManager<ApplicationUser> userManager)
        {
            _paymentRepo = paymentRepo;
            _userManager = userManager;
        }
        public async Task<PaymentDto> ProcessPaymentAsync(Guid orderId, Guid buyerId)
        {
            var order = await _paymentRepo.GetOrderWithItemsAsync(orderId, buyerId);

            if (order == null)
            {
                throw new Exception("Order not found");
            }

            if (order.PaymentStatus == PaymentStatus.Paid)
            {
                return await MapToDto(order);
            }
            else
            {
                order.PaymentStatus = PaymentStatus.Paid;
                order.OrderStatus = OrderStatus.Paid;

                _paymentRepo.Update(order);
                await _paymentRepo.Save(order);

                return await MapToDto(order);
            }
        }
        public async Task<PaymentDto> GetPaymentStatusAsync(Guid orderId, Guid buyerId)
        {
            var order = await _paymentRepo.GetOrderWithItemsAsync(orderId, buyerId);

            if (order == null)
            {
                throw new Exception("Order not found");
            }
            else
            {
                return await MapToDto(order);
            }
        }
        private async Task<PaymentDto> MapToDto(Order order)
        {
            var user = await _userManager.FindByIdAsync(order.BuyerId.ToString());
            return new PaymentDto()
            {
                Amount = order.TotalAmount,
                BuyerName = user != null ? $"{user.FirstName} {user.LastName}" : "Unkown",
                BuyerEmail = user != null ? $"{user.Email}" : "unkown Email",
                PaymentStatus = order.PaymentStatus.ToString(),
                OrderId = order.Id
            };
        }
    }
}
