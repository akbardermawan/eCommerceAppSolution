

using System.ComponentModel.DataAnnotations;


namespace eCommerceApp.Domain.Entities.Cart
{
    public class CartEntity
    {

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserId { get; set; }

        // Product yang ditambahkan ke cart
        [Required]
        public Guid ProductId { get; set; }

        // Quantity yang nantinya akan menjadi OrderItem.Qty
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
