using E_Commerce.Application.Features.PaymentDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface
{
    public interface IPaymentService
    {
        Task<PaymentDto> ProcessPaymentAsync(Guid orderId, Guid buyerId);
        Task<PaymentDto> GetPaymentStatusAsync(Guid orderId, Guid buyerId);

    }
}
