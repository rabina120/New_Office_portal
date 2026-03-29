namespace crudoperationusingwebapi
{
    public class Credentials
    {
        public string Customerurl { get; private set; } = "https://localhost:7057/api/Customers/RegisterCustomer";
        public string Loginurl { get; private set; } = "https://localhost:7057/api/Customers/Login";

        public string Categoryurl { get; private set; } = "https://localhost:7057/api/Categories/CreateCategory";
        public string GetAllCategoryurl { get; private set; } = "https://localhost:7057/api/Categories/GetAllCategories";
        public string UpdateCategoryurl { get; private set; } = "https://localhost:7057/api/Categories/UpdateCategory";
        public string GetByIdCategoryurl { get; private set; } = "https://localhost:7057/api/Categories/GetCategoryById";
        public string DeleteByIdCategoryurl { get; private set; } = "https://localhost:7057/api/Categories/DeleteCategory";
        public string CreateProductUrl { get; private set; } = "https://localhost:7057/api/Products/CreateProduct";    
        public string GetALLProductUrl { get; private set; } = "https://localhost:7057/api/Products/GetAllProducts";
        public string CreateAddressUrl { get; private set; } = "https://localhost:7057/api/Addresses/CreateAddress";



    }
}
