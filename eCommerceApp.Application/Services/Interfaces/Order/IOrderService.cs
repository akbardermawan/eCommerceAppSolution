using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Order.Create;
using eCommerceApp.Application.DTOs.Order.Get;
using eCommerceApp.Application.DTOs.Order.Payment;
using eCommerceApp.Domain.Entities.Order;

namespace eCommerceApp.Application.Services.Interfaces.Order
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(CreateOrderDto order);
        Task<OrderResponse> CreateOrderAsyncV2(CreateOrderV2Dto order);
        Task<GetOrderDto> GetByIdAsync(Guid id);
        Task<IEnumerable<GetOrderDto>> GetAll();
        Task<ServiceResponse> Payment (PaymentDto payment);

    }
}
