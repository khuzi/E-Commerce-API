using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Features.ProductDTO
{
    public class CreateProductDto
    {
        [Required]
        public  string? Name { get; set; }
        [Required]
        [Range(0.01,double.MaxValue,ErrorMessage ="Price must be greater than zero.")]
        public decimal Price { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
    }
}
