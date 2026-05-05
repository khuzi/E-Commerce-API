using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Features.BasketDTO
{
    public class AddBasketItemDto
    {
        public Guid ProductId { get; set; }
        [Range(1,double.MaxValue,ErrorMessage ="Quantity must be greater than zero.")]
        public int Quantity { get; set; }
    }
}
