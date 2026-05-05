using E_Commerce.Application.Features.BasketDTO;
using E_Commerce.Application.Interface.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _service;
        public BasketController(IBasketService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetUserBasket()
        {
            var buyerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var basket = await _service.GetBasketAsync(buyerId);

            if (basket == null)
            {
                return NotFound();
            }
            return Ok(basket);
        }
        [HttpPost]
        public async Task<IActionResult> AddItem([FromBody] AddBasketItemDto dto)
        {
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrEmpty(userClaim))
            {
                return BadRequest("ID not found in token");
            }
            var buyerId = Guid.Parse(userClaim);

            var basket = await _service.AddItemToBasketAsync(buyerId , dto.ProductId , dto.Quantity);
            if (basket == null)
            {
                return BadRequest();
            }
            return Ok(basket);
        }
        [HttpDelete]
        public async Task<IActionResult> RemoveItem([FromQuery] Guid productId, [FromQuery] int quantity)
        {
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrEmpty(userClaim))
            {
                return BadRequest("ID not found in token");
            }
            var buyerId = Guid.Parse(userClaim);

            var basket = await _service.RemoveItemFromBasketAsync(buyerId, productId, quantity);
            if (basket == null)
            {
                return BadRequest();
            }
            return Ok(basket);
        }
    }
}
