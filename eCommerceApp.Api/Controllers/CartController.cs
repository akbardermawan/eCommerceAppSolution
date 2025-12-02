using eCommerceApp.Application.DTOs.Cart;
using eCommerceApp.Application.Services.Interfaces.Cart;
using Microsoft.AspNetCore.Mvc;

namespace eCommerceApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CreateCartDto request)
        {
            var response = await _cartService.AddToCart(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpGet("cart-by-user/{id:guid}")]
        public async Task<IActionResult> GetCartByUser(Guid id)
        {
            var data = await _cartService.GetCartByUser(id);
            return data != null ? Ok(data): NotFound(data);
        }

        [HttpGet("cart-total/{id:guid}")]
        public async Task<IActionResult> GetTotalPriceCartByUser(Guid id)
        {
            var data = await _cartService.TotalPriceCart(id);
            return Ok( data );
        }

        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _cartService.DeleteAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);

        }
    }
}
