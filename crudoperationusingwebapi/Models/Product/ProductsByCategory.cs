using Microsoft.AspNetCore.Mvc.Rendering;

namespace crudoperationusingwebapi.Models.Product
{
    public class ProductsByCategory
    {
        public int categoryId { get; set; }
        public List<SelectListItem> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}
