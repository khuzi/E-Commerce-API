using E_Commerce.Application.Features;
using E_Commerce.Application.Features.ProductDTO;
using E_Commerce.Application.Interface.IReopsitory;
using E_Commerce.Application.Interface.IService;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        public ProductService(IProductRepository Productrepo, ICategoryRepository Categoryrepo)
        {
            _productRepo = Productrepo;
            _categoryRepo = Categoryrepo;
        }
        public async Task<ProductDto> GetProductByIdAsync(Guid id)
        {
            var product = await _productRepo.GetByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product Not Found.");
            }

            return new ProductDto()
            {
                Id = id,
                CategoryName = product.Category?.Name ?? "Product is not assign to Category",
                Name = product.Name,
                Price = product.Price,  
                Quantity = product.Quantity,
            };
        }
        public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductRequestParameter parameters)
        {
            var products = await _productRepo.GetProductsAsync(parameters);
            
            if (products == null)
            {
                throw new Exception("Products not found.");
            }

            var dtoList = products.Data.Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity,
                Availability = p.Availability,
                CategoryName = p.Category?.Name != null ? $"{p.Category.Name}" : "Unkown",
            }).ToList();

            return new PagedResult<ProductDto>()
            {
                Data = dtoList,
                PageNumber = products.PageNumber,
                PageSize = products.PageSize,
                TotalCount = products.TotalCount
            };
        }
        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            var product = new Product()
            {
                Id = Guid.NewGuid(),
                Name = dto.Name != null ? $"{dto.Name}" : throw new Exception("Provide Product name."),
                IsDeleted = false,
                CategoryId = dto.CategoryId,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow,
            };
            
            await _productRepo.AddAsync(product);

            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            
            if (category == null)
            {
                return MapToDto(product);
            }
            else
            {
                return MapToDto(product);
            }
        }
        public async Task<bool> UpdateProductAsync(Guid id, UpdateProductDto dto)
        {
            var product = await _productRepo.GetByIdAsync(id);

            if (product == null)
            {
                return false;
            }

            product.Name = dto.Name != null ? $"{dto.Name}" : throw new Exception("Please provide product name.");
            product.UpdatedAt = DateTime.UtcNow;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.CategoryId = dto.CategoryId;
            
            await _productRepo.UpdateAsync(product);

            return true;
        }
        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _productRepo.GetByIdAsync(id);

            if (product == null)
            {
                return false;
            }

            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            
            await _productRepo.UpdateAsync(product);

            return true;
        }
        private ProductDto MapToDto(Product product)
        {
            return new ProductDto()
            {
                Id = product.Id,
                Name = product.Name,
                CategoryName = product.Category?.Name != null ? $"{product.Category.Name}" : "Unknown",
                Price = product.Price,
                Quantity = product.Quantity,
                Availability = product.Availability
            };
        }
    }
}
