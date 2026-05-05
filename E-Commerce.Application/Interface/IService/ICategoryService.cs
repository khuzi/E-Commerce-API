using E_Commerce.Application.Features;
using E_Commerce.Application.Features.CategoryDTO;
using E_Commerce.Application.Features.Pagination_Filter_Sorting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface
{
    public interface ICategoryService
    {
        Task<CategoryDto> GetCategoryByIdAsync(Guid id);
        Task<PagedResult<CategoryDto>> GetCategoryAsync(CategoryRequestParameter parameter);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
        Task<bool> UpdateCategoryAsync(Guid id, UpdateCategoryDto dto);
        Task<bool> DeleteCategoryAsync(Guid id);
    }
}
