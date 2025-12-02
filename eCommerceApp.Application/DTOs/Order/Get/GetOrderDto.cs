

namespace eCommerceApp.Application.DTOs.Order.Get
{
    public class GetOrderDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public List<GetOrderItemDto> OrderItems { get; set; } = new();

        public GetShippingAddressDto? ShippingAddress { get; set; }

        public Guid PaymentMethodId { get; set; }
        public GetPaymentMethodDto? PaymentMethod { get; set; }

        public decimal ItemsPrice { get; set; }
        public decimal TaxPrice { get; set; }
        public decimal ShippingPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public bool IsPaid { get; set; }
        public bool IsDelivered { get; set; }

        
    }
}
