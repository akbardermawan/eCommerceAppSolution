

namespace eCommerceApp.Application.DTOs.Cart
{
    public class CartBaseDto
    {
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
