using eCommerceApp.Domain.Entities.Order;
using eCommerceApp.Domain.Interfaces.Order;
using eCommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApp.Infrastructure.Repositories.Order
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderEntity?>> GetAll()
        {
            return await _context.Orders
           .Include(o => o.OrderItems)
           .Include(o => o.PaymentMethod)
           .Include(o => o.ShippingAddress)
           .AsNoTracking()
           .ToListAsync();
        }

        public async Task<OrderEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.PaymentMethod)
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
