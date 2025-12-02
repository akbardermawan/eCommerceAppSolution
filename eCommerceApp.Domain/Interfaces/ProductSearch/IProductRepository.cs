

using eCommerceApp.Domain.Entities;

namespace eCommerceApp.Domain.Interfaces.ProductSearch
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> SearchByNameAsync(string name);
    }
}
