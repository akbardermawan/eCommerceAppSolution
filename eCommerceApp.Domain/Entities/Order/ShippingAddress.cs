namespace eCommerceApp.Domain.Entities.Order
{
    public class ShippingAddress
    {
        public Guid Id { get; set; }

        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        // FK one-to-one
        public Guid OrderId { get; set; }
        public OrderEntity? Order { get; set; }
    }
}
