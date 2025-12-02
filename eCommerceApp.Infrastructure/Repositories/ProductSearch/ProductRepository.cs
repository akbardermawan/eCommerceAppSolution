

using eCommerceApp.Application.DTOs.Product;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Interfaces.ProductSearch;
using eCommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApp.Infrastructure.Repositories.ProductSearch
{
    
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> SearchByNameAsync(string name)
        {


            // Ubah ke huruf kecil agar pencarian tidak peka kapital
            var lowerName = name.ToLower();

            var products = await _context.Products
                .Where(p => p.Name != null && p.Name.ToLower().Contains(lowerName))
                .ToListAsync();

            return products.Any() ? products : new List<Product>();
        }
    }
}
