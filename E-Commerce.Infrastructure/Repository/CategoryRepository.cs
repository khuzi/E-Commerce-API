using E_Commerce.Application.Features;
using E_Commerce.Application.Features.CategoryDTO;
using E_Commerce.Application.Features.Pagination_Filter_Sorting;
using E_Commerce.Application.Interface.IReopsitory;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;
        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<Category> GetByIdAsync(Guid id)
        {
            return await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }
        public async Task<PagedResult<Category>> GetCategoryAsync(CategoryRequestParameter parameter)
        {
            var query = _db.Categories
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameter.Search))
            {
                query = query.Where(p => p.Name.Contains(parameter.Search));
            }

            var totalcount = await query.CountAsync();

            var category = await query
                .Skip((parameter.PageNumber - 1) * (parameter.PageSize))
                .Take(parameter.PageSize)
                .Select(c => new Category()
                {
                    Id = c.Id,
                    Name = c.Name,
                }).ToListAsync();

            return new PagedResult<Category>()
            {
                Data = category,
                PageNumber = parameter.PageNumber,
                PageSize = parameter.PageSize,
                TotalCount = totalcount
            };
        }
        public async Task Add(Category category)
        {
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
        }
        public async Task Update(Category category)
        {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync();
        }
    }
}
