using E_Commerce.Application.Features;
using E_Commerce.Application.Features.CategoryDTO;
using E_Commerce.Application.Features.Pagination_Filter_Sorting;
using E_Commerce.Application.Interface;
using E_Commerce.Application.Interface.IReopsitory;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        public CategoryService(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        public async Task<CategoryDto> GetCategoryByIdAsync(Guid id)
        {

            var category = await _categoryRepo.GetByIdAsync(id);

            if (category == null)
            {
                throw new Exception("Category not found.");
            }
        
            return MapToDto(category);
        }
        public async Task<PagedResult<CategoryDto>> GetCategoryAsync(CategoryRequestParameter parameter)
        {
            var category = await _categoryRepo.GetCategoryAsync(parameter);

            if (category == null)
            {
                throw new Exception("Categories not found.");
            }

            var dtoList = category.Data.Select(c => new CategoryDto()
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();

            return new PagedResult<CategoryDto>()
            {
                Data = dtoList,
                PageNumber = category.PageNumber,
                PageSize = category.PageSize,
                TotalCount = category.TotalCount
            };
        }
        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var category = new Category()
            {
                Id = Guid.NewGuid(),
                Name = dto.Name != null ? $"{dto.Name}" : throw new Exception("Name not povided."),
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
            };
            
            await _categoryRepo.Add(category);

            return MapToDto(category);
        }
        public async Task<bool> UpdateCategoryAsync(Guid id, UpdateCategoryDto dto)
        {
            var category = await _categoryRepo.GetByIdAsync(id);

            if (category == null)
            {
                return false;
            }

            category.Name = dto.Name != null ? $"{dto.Name}":"unkown";
            category.UpdatedAt = DateTime.UtcNow;

            await _categoryRepo.Update(category);

            return true;
        }
        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);

            if (category == null)
            {
                return false;
            }

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;
            
            await _categoryRepo.Update(category);

            return true;
        }
        private CategoryDto MapToDto(Category category)
        {
            return new CategoryDto()
            {
                Id = category.Id,
                Name = category.Name,
            };
        }
    }
}
