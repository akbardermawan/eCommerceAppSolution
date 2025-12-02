

using eCommerceApp.Domain.Entities.Order;

namespace eCommerceApp.Domain.Interfaces.Order
{
    public interface IOrderRepository
    {
        Task<IEnumerable<OrderEntity?>> GetAll();
        Task<OrderEntity?> GetByIdAsync(Guid id);
    }
        
}
