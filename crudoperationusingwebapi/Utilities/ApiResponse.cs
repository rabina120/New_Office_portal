using crudoperationusingwebapi.Models.Product;

namespace crudoperationusingwebapi.Utilities
{
    public class ProductData
    {
        public List<Product> Products { get; set; }
    }

    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
