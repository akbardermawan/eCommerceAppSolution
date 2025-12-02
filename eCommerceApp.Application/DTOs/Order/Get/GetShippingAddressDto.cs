

namespace eCommerceApp.Application.DTOs.Order.Get
{
    public class GetShippingAddressDto
    {
        public Guid Id { get; set; }

        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
    }
}
