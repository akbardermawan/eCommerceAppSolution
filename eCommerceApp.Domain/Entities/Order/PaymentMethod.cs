using eCommerceApp.Domain.Entities.Order;

public class PaymentMethod
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }

    // One PaymentMethod digunakan banyak Order
    public List<OrderEntity>? Orders { get; set; }
}
