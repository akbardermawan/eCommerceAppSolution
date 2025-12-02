

using eCommerceApp.Domain.Entities.Cart;

namespace eCommerceApp.Domain.Interfaces.Cart
{
    public interface ICart
    {
        Task<int> AddToCart(CartEntity cart);
        Task<IEnumerable<CartEntity>> GetCartByUser(Guid id);
       
    }
}
