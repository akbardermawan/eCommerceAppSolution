namespace eCommerceApp.Domain.Entities.Order
{
    public class OrderItem
    {
        public Guid Id { get; set; }

        public string? ProductName { get; set; }
        public int QuantityOrder { get; set; }
        public decimal Price { get; set; }

        public Guid ProductId { get; set; }

        public Guid OrderId { get; set; }
        public OrderEntity? Order { get; set; }
    }
}
