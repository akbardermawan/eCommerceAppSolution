

using AutoMapper;
using eCommerceApp.Application.DTOs.Order.Create;
using eCommerceApp.Application.Services.Interfaces.Order;
using eCommerceApp.Domain.Interfaces.Order;

namespace eCommerceApp.Application.Services.Implementations.Order
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IPaymentMethodRepository _paymentMethod;
        private readonly IMapper _mapper;

        public PaymentMethodService(IPaymentMethodRepository paymentMethod, IMapper mapper)
        {
            _paymentMethod = paymentMethod;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetPaymentMethod>> GetPaymentMethods()
        {
           var methods = await _paymentMethod.GetPaymentMethodsAsync();
            if (!methods.Any()) return Enumerable.Empty<GetPaymentMethod>();

            return _mapper.Map<IEnumerable<GetPaymentMethod>>(methods);
        }
    }
}
