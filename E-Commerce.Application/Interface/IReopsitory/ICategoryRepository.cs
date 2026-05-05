using E_Commerce.Application.Features;
using E_Commerce.Application.Features.CategoryDTO;
using E_Commerce.Application.Features.Pagination_Filter_Sorting;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IReopsitory
{
    public interface ICategoryRepository
    {
        Task<Category> GetByIdAsync(Guid id);
        Task<PagedResult<Category>> GetCategoryAsync(CategoryRequestParameter parameter);
        Task Add(Category category);
        Task Update(Category category); // ✅ used for both update and soft delete
    }
}
