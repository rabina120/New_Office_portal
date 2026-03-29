namespace crudoperationusingwebapi.Models.Product
{
    public class ProductVariantResponseDTO
    {
        public int VariantId { get; set; }
        public int ProductId { get; set; }
        public int ColorId { get; set; }
        public string ColorName { get; set; }
        public string ColorCode { get; set; }
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable { get; set; }
    }
}
