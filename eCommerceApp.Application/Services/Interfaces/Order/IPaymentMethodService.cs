using eCommerceApp.Application.DTOs.Order.Create;

namespace eCommerceApp.Application.Services.Interfaces.Order
{
    public interface IPaymentMethodService
    {
        Task<IEnumerable<GetPaymentMethod>> GetPaymentMethods();
    }
}
