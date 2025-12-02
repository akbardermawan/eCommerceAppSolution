using eCommerceApp.Application.DTOs.Order.Create;
using eCommerceApp.Application.Services.Interfaces.Order;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerceApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentMethodService _paymentMethodService;

        public PaymentController (IPaymentMethodService paymentMethodService)
        {
            _paymentMethodService = paymentMethodService;
        }
        [HttpGet("payment-methods")]
        public async Task<ActionResult<IEnumerable<GetPaymentMethod>>> GetPaymentMethods()
        {
            var methods = await _paymentMethodService.GetPaymentMethods();  
            if (!methods.Any())
            {
                return NotFound();
            } else
            {
                return Ok(methods);
            }
        }
    }
}
