using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities
{
    public class Basket
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BuyerId { get; set; } = Guid.Empty;
        public List<BasketItem> Items { get; set; } = new List<BasketItem>();

        public void AddItem(Guid productId, int quantity)
        {
            var existingItem = Items.FirstOrDefault(items => items.ProductId == productId);
           
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new BasketItem { ProductId = productId, Quantity = quantity });
            }
        }
        public void RemoveItem(Guid productId, int quantity)
        {
            var existingItem = Items.FirstOrDefault(items => items.ProductId == productId);
            
            if (existingItem == null)
            {
                throw new Exception("Product not found.");
            }
            else
            {
                existingItem.Quantity -= quantity;
            }
            
            if(existingItem.Quantity <= 0) 
            {
                Items.Remove(existingItem);
            }
        }
    }
}
