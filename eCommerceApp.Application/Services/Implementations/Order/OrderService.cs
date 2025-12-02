using AutoMapper;
using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Order.Create;
using eCommerceApp.Application.DTOs.Order.Get;
using eCommerceApp.Application.DTOs.Order.Payment;
using eCommerceApp.Application.Helper;
using eCommerceApp.Application.Services.Interfaces.Order;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Entities.Order;
using eCommerceApp.Domain.Interfaces;
using eCommerceApp.Domain.Interfaces.Authentication;
using eCommerceApp.Domain.Interfaces.Cart;
using eCommerceApp.Domain.Interfaces.Order;

namespace eCommerceApp.Application.Services.Implementations.Order
{
    public class OrderService : IOrderService
    {
        private readonly IGeneric<OrderEntity> _orderGeneric;
        private readonly IOrderRepository _orderRepository;
        private readonly ICart _cartRepository;
        private readonly IUserManagement _userManagement;
        private readonly IGeneric<Product> _productRepository;
        private readonly IMapper _mapper;

        public OrderService(IGeneric<OrderEntity> orderGeneric, ICart cartRepository, IUserManagement userManagement,
            IGeneric<Product> productRepository, IOrderRepository orderRepository, IMapper mapper)
        {
            _orderGeneric = orderGeneric;
            _cartRepository = cartRepository;
            _userManagement = userManagement;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<OrderResponse> CreateOrderAsync(CreateOrderDto dto)
        {

            if (dto.UserId  == Guid.Empty)
                return new OrderResponse(false, "user id not found");

            var user = await _userManagement.GetUserById(dto.UserId.ToString());
            if (user == null)
                return new OrderResponse(false, "user not found");

            // Ambil semua cart user
            var carts = await _cartRepository.GetCartByUser(dto.UserId);
            if (carts == null || !carts.Any())
                return new OrderResponse(false, "Cart is empty");

            decimal total = 0;
            var orderItems = new List<OrderItem>();

            // Ambil product berdasarkan ProductId
            foreach (var cart in carts)
            {
                var product = await _productRepository.GetByIdAsync(cart.ProductId);

                if (product == null)
                    return new OrderResponse(false, $"Product with ID {cart.ProductId} not found");

                if (!product.Price.HasValue)
                    return new OrderResponse(false, $"Product {product.Name} has no price");

                decimal price = product.Price.Value;

                total += price * cart.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    QuantityOrder = cart.Quantity,
                    Price = price
                });
            }

            // Membuat order
            var order = new OrderEntity
            {
                UserId = dto.UserId,
                PaymentMethodId = dto.PaymentMethodId,
                ItemsPrice = total,
                TotalPrice = total,
                IsPaid = false,
                IsDelivered = false,
                OrderItems = orderItems
            };

            // mapping shipping address
            if (dto.ShippingAddress == null)
                return new OrderResponse(false, "Shipping address is required");

            order.ShippingAddress = new ShippingAddress
            {
                Address = dto.ShippingAddress.Address,
                City = dto.ShippingAddress.City,
                PostalCode = dto.ShippingAddress.PostalCode,
                Country = dto.ShippingAddress.Country
            };

            // Simpan order
           var result = await _orderGeneric.AddAsync(order);

            // If repository returns null or fails
            if (result <= 0)
                return new OrderResponse(false, "Failed to create order");

            return new OrderResponse(
                Success: true,
                Message: "Order berhasil dibuat",
                OrderId: order.Id
            );
        }

        public async Task<OrderResponse> CreateOrderAsyncV2(CreateOrderV2Dto dto)
        {
            // === 1. Validasi User ===
            if (dto.UserId == Guid.Empty)
                return new OrderResponse(false, "User ID not found");

            var user = await _userManagement.GetUserById(dto.UserId.ToString());
            if (user == null)
                return new OrderResponse(false, "User not found");

            // === 2. Validasi Order Product ===
            if (dto.OrderProductItem == null)
                return new OrderResponse(false, "Order item is required");

            var productId = dto.OrderProductItem.ProductId;
            var quantity = dto.OrderProductItem.Quantity;

            if (productId == Guid.Empty)
                return new OrderResponse(false, "Product ID is missing");

            if (quantity <= 0)
                return new OrderResponse(false, "Quantity must be greater than zero");

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return new OrderResponse(false, $"Product with ID {productId} not found");

            if (!product.Price.HasValue)
                return new OrderResponse(false, $"Product {product.Name} has no price");

            var price = product.Price.Value;
            var total = price * quantity;

            // === 3. Order Items ===
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    QuantityOrder = quantity,
                    Price = price
                }
            };

            // === 4. Validasi Shipping Address ===
            if (dto.ShippingAddress == null)
                return new OrderResponse(false, "Shipping address is required");

            var shippingAddress = new ShippingAddress
            {
                Address = dto.ShippingAddress.Address,
                City = dto.ShippingAddress.City,
                PostalCode = dto.ShippingAddress.PostalCode,
                Country = dto.ShippingAddress.Country
            };

            // === 5. Membuat Order ===
            var order = new OrderEntity
            {
                UserId = dto.UserId,
                PaymentMethodId = dto.PaymentMethodId,
                ItemsPrice = total,
                TotalPrice = total,
                IsPaid = false,
                IsDelivered = false,
                OrderItems = orderItems,
                ShippingAddress = shippingAddress
            };

            // === 6. Simpan ke Database ===
            var result = await _orderGeneric.AddAsync(order);

            if (result <= 0)
                return new OrderResponse(false, "Failed to create order");

            // === 7. Berhasil ===
            return new OrderResponse(
                Success: true,
                Message: "Order berhasil dibuat",
                OrderId: order.Id
            );
        }

        public async Task<IEnumerable<GetOrderDto>> GetAll()
        {
            var rawData = await _orderRepository.GetAll();
            if (rawData == null || !rawData.Any())
                return Enumerable.Empty<GetOrderDto>();

            return rawData.Select(o => o!.ToDto());
        }

        public async Task<GetOrderDto> GetByIdAsync(Guid id)
        {
           var rawData = await _orderRepository.GetByIdAsync(id);
            if(rawData == null)
            {
                return new GetOrderDto();
            }


            return rawData.ToDto(); // mapping menggunakan mapper

        }


        public async Task<ServiceResponse> Payment(PaymentDto payment)
        {
            // Validasi input (Guid tidak bisa null, tapi bisa Guid.Empty)
            if (payment.OrderId == Guid.Empty)
                return new ServiceResponse(false, "OrderId is required");

            if (payment.UserId == Guid.Empty)
                return new ServiceResponse(false, "UserId is required");

            Guid orderId = payment.OrderId;
            Guid userId = payment.UserId;

            // Ambil order
            var order = await _orderGeneric.GetByIdAsync(orderId);
            if (order == null)
                return new ServiceResponse(false, "Order not found");

            // Pastikan user adalah pemilik order
            if (order.UserId != userId)
                return new ServiceResponse(false, "User is not allowed to pay this order");

            // Cek apakah order sudah dibayar
            if (order.IsPaid)
                return new ServiceResponse(false, "Order is already paid");

            // Update status
            order.IsPaid = true;
            order.UpdatedAt = DateTime.UtcNow;

            await _orderGeneric.UpdateAsync(order);

            return new ServiceResponse(true, "Payment Success");
        }
    }
}
