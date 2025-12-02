using eCommerceApp.Domain.Entities.Order;
using eCommerceApp.Domain.Interfaces.Order;
using eCommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApp.Infrastructure.Repositories.Order
{
    public class PaymentMethodRepository : IPaymentMethodRepository
    {
        private readonly AppDbContext _appDbContext;

        public PaymentMethodRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<IEnumerable<PaymentMethod>> GetPaymentMethodsAsync()
        {
           return await _appDbContext.PaymentMethods.AsNoTracking().OrderBy(pm=>pm.Name).ToListAsync();  
        }
    }
}
