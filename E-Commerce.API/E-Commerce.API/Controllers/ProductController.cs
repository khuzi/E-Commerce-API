using E_Commerce.Application.Exceptions;
using E_Commerce.Application.Features;
using E_Commerce.Application.Features.ProductDTO;
using E_Commerce.Application.Interface.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetAll([FromQuery] ProductRequestParameter parameter)
        {
            var product = await _productService.GetProductsAsync(parameter);
            return Ok(product);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} is not found.");
            }
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var product = await _productService.CreateProductAsync(dto);
            if (product == null)
            {
                throw new NotFoundException($"Product {dto.Name} is not found.");
            }
            return CreatedAtAction(nameof(GetById),new {id = product.Id},product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id,UpdateProductDto dto)
        {
            var product = await _productService.UpdateProductAsync(id, dto);
            if (!product)
            {
                throw new NotFoundException($"Product with ID {id} is not found.");
            }
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id)
        {
            var product = await _productService.DeleteProductAsync(id);
            if (!product)
            {
                throw new NotFoundException($"Product with ID {id} is not found.");
            }
            return NoContent();
        }
    }
}
