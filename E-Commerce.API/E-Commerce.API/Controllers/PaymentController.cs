using E_Commerce.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;
        public PaymentController(IPaymentService service)
        {
           _service = service;
        }
        [HttpPost("{orderId}")]
        public async Task<IActionResult> ProcessPayment(Guid orderId)
        {
            var buyerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _service.ProcessPaymentAsync(orderId, buyerId);
            if (result == null)
            {
                return NotFound("Order not found.");
            }
            return Ok(result);
        }
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetPaymentStatus(Guid orderId)
        {
            var buyerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _service.GetPaymentStatusAsync(orderId, buyerId);
            if (result == null)
            {
                return NotFound("Order not found.");
            }
            return Ok(result);
        }
    }
}
