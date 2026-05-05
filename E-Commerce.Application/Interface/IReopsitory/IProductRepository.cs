using E_Commerce.Application.Features;
using E_Commerce.Application.Features.ProductDTO;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IReopsitory
{
    public interface IProductRepository 
    {
        Task<Product> GetByIdAsync(Guid id);
        Task<PagedResult<Product>> GetProductsAsync(ProductRequestParameter parameters);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);// ✅ used for both update and soft delete
    }
}
