

using eCommerceApp.Domain.Entities;

namespace eCommerceApp.Domain.Interfaces.CategorySpecifics
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(Guid categoryId);
    }
}
