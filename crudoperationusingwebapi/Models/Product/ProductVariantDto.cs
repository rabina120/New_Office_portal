namespace crudoperationusingwebapi.Models.Product
{
    public class ProductVariantDto
    {
        public int ColorId { get; set; }
        public int SizeId { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public List<IFormFile> ImageUrls { get; set; } = new();
    }
}
