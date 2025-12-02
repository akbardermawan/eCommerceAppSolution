namespace eCommerceApp.Domain.Entities.Order
{
    public class OrderEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        // Relasi ke OrderItem
        public List<OrderItem> OrderItems { get; set; } = new();

        // Relasi ke ShippingAddress (One-to-One)
        public ShippingAddress? ShippingAddress { get; set; }

        // Relasi ke PaymentMethod
        public Guid PaymentMethodId { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }

        // Financials
        public decimal ItemsPrice { get; set; }
        public decimal TaxPrice { get; set; } = 0;
        public decimal ShippingPrice { get; set; } = 0;
        public decimal TotalPrice { get; set; }

        public bool IsPaid { get; set; } = false;
        public bool IsDelivered { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
