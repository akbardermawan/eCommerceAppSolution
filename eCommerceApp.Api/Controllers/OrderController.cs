using eCommerceApp.Application.DTOs.Order.Create;
using eCommerceApp.Application.DTOs.Order.Payment;
using eCommerceApp.Application.Services.Interfaces.Order;
using Microsoft.AspNetCore.Mvc;

namespace eCommerceApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IOrderService orderService, IPaymentMethodService paymentMethodService) : Controller
    {
        [HttpPost("add")]
        public async Task<IActionResult> Add(CreateOrderDto order)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await orderService.CreateOrderAsync(order);
            return result.Success ? Ok(result) : BadRequest(result);

        }

        [HttpPost("add-v2")]
        public async Task<IActionResult> AddV2(CreateOrderV2Dto order)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await orderService.CreateOrderAsyncV2(order);
            return result.Success ? Ok(result) : BadRequest(result);

        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var data = await orderService.GetAll();
            return data.Any() ? Ok(data) : NotFound(data);
        }

        [HttpGet("single/{id:guid}")]
        public async Task<IActionResult> GetSingle(Guid id)
        {
            var data = await orderService.GetByIdAsync(id);
            return data != null ? Ok(data) : NotFound(data);
        }

        [HttpGet("payment-method")]
        public async Task<IActionResult> GetPaymentMethod()
        {
           
            var result = await paymentMethodService.GetPaymentMethods();
            return result.Any() ? Ok(result) : BadRequest(result);

        }

        [HttpPost("payment")]
        public async Task<IActionResult> Payment([FromBody] PaymentDto payment)
        {
            var result = await orderService.Payment(payment);
            return result.Success ? Ok(result) : BadRequest(result);

        }
    }
}
