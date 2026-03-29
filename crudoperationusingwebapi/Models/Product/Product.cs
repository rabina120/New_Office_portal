using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace crudoperationusingwebapi.Models.Product
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string EntryBy { get; set; }
        public int DiscountPercentage { get; set; }

        // Variants
        public List<ProductVariantDto> Variants { get; set; } = new();

        // Dropdowns
        public List<SelectListItem> Categories { get; set; }
        public List<SelectListItem> Colors { get; set; }
        public List<SelectListItem> Sizes { get; set; }

    }
}
