using eCommerceApp.Domain.Entities.Order;

namespace eCommerceApp.Domain.Interfaces.Order
{
    public interface IPaymentMethodRepository
    {
        Task<IEnumerable<PaymentMethod>> GetPaymentMethodsAsync();

    }
}
