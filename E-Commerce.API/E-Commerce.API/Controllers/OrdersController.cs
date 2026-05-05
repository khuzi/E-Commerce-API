using E_Commerce.Application.Features.OrderDTO;
using E_Commerce.Application.Interface.IService;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrdersController(IOrderService service)
        {
            _service = service;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/all_orders")]
        public async Task<IActionResult> GetAllOrdersForAdmin()
        {
            var orders = await _service.GetAllOrdersForAdminAsync();
            return Ok(orders);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userClaim))
            {
                return BadRequest("ID not found in token");
            }
            var buyerId = Guid.Parse(userClaim);

            var orders = await _service.GetOrdersByBuyerAsync(buyerId);
            return Ok(orders);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userClaim))
            {
                return BadRequest("ID not found in token");
            }
            var buyerId = Guid.Parse(userClaim);

            var order = await _service.GetOrderWithItemAsync(id, buyerId);
            if (order == null)
            {
                return NotFound("Order not found.");
            }
            return Ok(order);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userClaim))
            {
                return NotFound("ID not found in token.");
            }

            var buyerId = Guid.Parse(userClaim);
            
            var order = await _service.CreateOrderAsync(buyerId, dto);
            
            if (order == null)
            {
                return BadRequest("Basket is empty");
            }
            else
            {
                return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id,[FromBody] OrderStatus status)
        {
            var order = await _service.UpdateOrderStatusAsync(id, status);
            if (!order)
            {
                return NotFound("Order not found.");
            }
            else
            {
                return NoContent();
            }
        }

    }
}
