
using AutoMapper;
using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Cart;
using eCommerceApp.Application.Services.Interfaces.Cart;
using eCommerceApp.Application.Services.Interfaces.Order;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Entities.Cart;
using eCommerceApp.Domain.Interfaces;
using eCommerceApp.Domain.Interfaces.Authentication;
using eCommerceApp.Domain.Interfaces.Cart;
using eCommerceApp.Domain.Interfaces.ProductSearch;

namespace eCommerceApp.Application.Services.Implementations.Cart
{
    public class CartService : ICartService
    {
        private readonly ICart _cartInterface;
        private readonly IGeneric<CartEntity> _cartRepository;
        private readonly IMapper _mapper;
        private readonly IGeneric<Product> _productInterface;
     
      
        private readonly IUserManagement _userManagement;


        public  CartService(ICart cartInterface, IMapper mapper, IGeneric<Product> productInterface,  
            IUserManagement userManagement, IGeneric<CartEntity> cartRepository)
        {
            _cartInterface = cartInterface;
            _mapper = mapper;
            _productInterface = productInterface;
            _userManagement = userManagement;
            _cartRepository = cartRepository;
        }
 
        public async Task<ServiceResponse> AddToCart(CreateCartDto request)
        {
            var product = await _productInterface.GetByIdAsync(request.ProductId);

            if (product == null)
                return new ServiceResponse(false, "Product not found");

            if (request.Quantity <= 0)
                return new ServiceResponse(false, "Quantity cat'not be zero");

            if (product.Quantity < request.Quantity)
                return new ServiceResponse(false, "Insufficient stock");

            var cart = new CartEntity
            {
                ProductId = request.ProductId,
                UserId = request.UserId,
                Quantity = request.Quantity,               
            };

            var result = await _cartInterface.AddToCart(cart);

            return result > 0
                ? new ServiceResponse(true, "Product added to cart")
                : new ServiceResponse(false, "Failed to add to cart");
        }
        
        //delete cart
        public async Task<ServiceResponse> DeleteAsync(Guid cartId)
        {
            int result = await _cartRepository.DeleteAsync(cartId);

            return result > 0 ? new ServiceResponse(true, "Product deletd!") :
                new ServiceResponse(false, "Product failed to be deleted");
        }

        public async Task<IEnumerable<GetCartDto>> GetCartByUser(Guid userId)
        {
            // Validasi userId
            if (userId == Guid.Empty)
                return Enumerable.Empty<GetCartDto>();

            // Convert Guid untuk service user
            string strUserId = userId.ToString();

            // Ambil user
            var user = await _userManagement.GetUserById(strUserId);
            if (user == null)
                return Enumerable.Empty<GetCartDto>();

            // Ambil cart user
            var carts = await _cartInterface.GetCartByUser(userId);

            var result = carts.Select(c => new GetCartDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                Quantity = c.Quantity,
               
            });

            // Jika cart null, kembalikan list kosong
            return result ?? Enumerable.Empty<GetCartDto>();
        }

        //total price cart 
        public async Task<decimal> TotalPriceCart(Guid userId)
        {
            if (userId == Guid.Empty)
                return 0;

            // Ambil seluruh cart user
            IEnumerable<CartEntity> carts = await _cartInterface.GetCartByUser(userId);

            if (carts == null || !carts.Any())
                return 0;

            decimal total = 0;

            foreach (var cart in carts)
            {
                // Ambil product berdasarkan ProductId
                var product = await _productInterface.GetByIdAsync(cart.ProductId);

                if (product != null && product.Price.HasValue)
                {
                    total += cart.Quantity * product.Price.Value;
                }
            }

            return total;
        }

    }
}
