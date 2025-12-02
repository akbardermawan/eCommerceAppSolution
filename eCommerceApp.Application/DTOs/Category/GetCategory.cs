using System.Text.Json.Serialization;
using eCommerceApp.Application.DTOs.Product;

namespace eCommerceApp.Application.DTOs.Category
{
    public class GetCategory : CategoryBase
    {
        public Guid Id { get; set; }

        [JsonIgnore] // ⛔ cegah siklus JSON
        public ICollection<GetProduct>? Products { get; set; }
    }

}
