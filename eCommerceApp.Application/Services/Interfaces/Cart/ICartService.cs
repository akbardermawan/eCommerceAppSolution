
using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Cart;
using eCommerceApp.Domain.Entities.Cart;

namespace eCommerceApp.Application.Services.Interfaces.Cart
{
    public interface ICartService
    {
        Task<ServiceResponse> AddToCart(CreateCartDto request);
        Task <ServiceResponse> DeleteAsync(Guid cartId);

        Task<IEnumerable<GetCartDto>> GetCartByUser(Guid userId);
        Task<decimal> TotalPriceCart(Guid userId);

    }
}
