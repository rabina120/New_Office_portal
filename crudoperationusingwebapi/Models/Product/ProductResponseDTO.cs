using Microsoft.AspNetCore.Mvc.Rendering;

namespace crudoperationusingwebapi.Models.Product
{
    public class ProductResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string EntryBy { get; set; }
        public int DiscountPercentage { get; set; }
        public string CategoryName { get; set; }
        public bool IsAvailable { get; set; }
 
        public DateTime? UpdateDate { get; set; }
       
        public string? UpdateBy { get; set; }

        // Variants
        public List<ProductVariantResponseDTO> Variants { get; set; } = new();

        // Dropdowns
        public List<SelectListItem> Categories { get; set; }
        public List<SelectListItem> Colors { get; set; }
        public List<SelectListItem> Sizes { get; set; }
    

    }
 
}
