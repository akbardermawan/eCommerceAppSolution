

namespace eCommerceApp.Application.DTOs.Order.Get
{
    public class GetOrderItemDto
    {
        public Guid Id { get; set; }

        public string? ProductName { get; set; }
        public int QuantityOrder { get; set; }
        public decimal Price { get; set; }

        public Guid ProductId { get; set; }
    }
}
