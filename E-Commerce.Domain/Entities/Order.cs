using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BuyerId { get; set; } = Guid.Empty;
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount => OrderItems.Sum(i => i.UnitPrice * i.Quantity);
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public ShippingAddress ShippingAddress { get; set; } = null!;
    }
}
