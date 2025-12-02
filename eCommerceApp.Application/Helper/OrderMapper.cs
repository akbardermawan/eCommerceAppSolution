

using eCommerceApp.Application.DTOs.Order.Get;
using eCommerceApp.Domain.Entities.Order;

namespace eCommerceApp.Application.Helper
{
    public static class OrderMapper
    {
        public static GetOrderDto ToDto(this OrderEntity order)
        {
            return new GetOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                PaymentMethodId = order.PaymentMethodId,

                ItemsPrice = order.ItemsPrice,
                TaxPrice = order.TaxPrice,
                ShippingPrice = order.ShippingPrice,
                TotalPrice = order.TotalPrice,

                IsPaid = order.IsPaid,
                IsDelivered = order.IsDelivered,
               

                OrderItems = order.OrderItems.Select(i => new GetOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    QuantityOrder = i.QuantityOrder,
                    Price = i.Price
                }).ToList(),

                ShippingAddress = order.ShippingAddress == null
                    ? null
                    : new GetShippingAddressDto
                    {
                        Id = order.ShippingAddress.Id,
                        Address = order.ShippingAddress.Address,
                        City = order.ShippingAddress.City,
                        PostalCode = order.ShippingAddress.PostalCode,
                        Country = order.ShippingAddress.Country
                    },

                PaymentMethod = order.PaymentMethod == null
                    ? null
                    : new GetPaymentMethodDto
                    {
                        Id = order.PaymentMethod.Id,
                        Name = order.PaymentMethod.Name
                    }
            };
        }
    }
}
