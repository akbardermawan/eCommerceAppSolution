namespace eCommerceApp.Application.DTOs.Order.Create
{
    public class CreateOrderDto
    {
        public Guid PaymentMethodId { get; set; }
        public Guid UserId { get; set; }
        public ShippingAddressDto? ShippingAddress { get; set; }
    }
}
