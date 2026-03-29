using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace crudoperationusingwebapi.Models.Product
{
    public class ProductDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        public int StockQuantity { get; set; }
       
        public string ImageUrl { get; set; }

        [Range(0, 100)]
        public int DiscountPercentage { get; set; }

        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int? ColorId { get; set; }
        [Required]
        public int? SizeId { get; set; }
        //[Required]
        //public IFormFile ImageFile { get; set; }

        public DateTime? EntryDate { get; set; }
        public string? EntryBy { get; set; }

        public List<SelectListItem>? Categories { get; set; }

        public List<SelectListItem>? Colors { get; set; }

        public List<SelectListItem>? Sizes { get; set; }

        public List<IFormFile> ImageFiles { get; set; } = new();


    }
}
