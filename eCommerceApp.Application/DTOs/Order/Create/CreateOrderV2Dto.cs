namespace eCommerceApp.Application.DTOs.Order.Create
{
    public class CreateOrderV2Dto
    {
        public Guid PaymentMethodId { get; set; }
        public Guid UserId { get; set; }
        public OrderProductItemDto? OrderProductItem { get; set; }
        public ShippingAddressDto? ShippingAddress { get; set; }
    }
}
