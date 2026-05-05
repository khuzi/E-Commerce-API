using E_Commerce.Application.Exceptions;
using E_Commerce.Application.Features;
using E_Commerce.Application.Features.CategoryDTO;
using E_Commerce.Application.Features.Pagination_Filter_Sorting;
using E_Commerce.Application.Interface;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResult<CategoryDto>>> GetAll([FromQuery] CategoryRequestParameter parameter)
        {
            var categories = await _categoryService.GetCategoryAsync(parameter);
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post(CreateCategoryDto dto)
        {
            var category = await _categoryService.CreateCategoryAsync(dto);
            if (category == null)
            {
                 throw new NotFoundException($"Category {dto.Name} is not found.");
            }
            return Ok(category);
        }
        
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateCategoryDto dto)
        {
            var category = await _categoryService.UpdateCategoryAsync(id, dto);
            if (!category)
            {
                throw new NotFoundException($"Category with ID {id} is not found.");
            }
            return NoContent();
        }
        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id)
        {
            var category = await _categoryService.DeleteCategoryAsync(id);
            if (!category)
            {
                throw new NotFoundException($"Category with ID {id} is not found.");
            }
            return NoContent();
        }
    }
}
