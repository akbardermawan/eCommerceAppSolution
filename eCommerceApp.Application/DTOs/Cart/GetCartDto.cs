

using System.ComponentModel.DataAnnotations;

namespace eCommerceApp.Application.DTOs.Cart
{
    public class GetCartDto : CartBaseDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
