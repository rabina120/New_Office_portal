using crudoperationusingwebapi;
using crudoperationusingwebapi.Models.Address;
using crudoperationusingwebapi.Models.Category;
using crudoperationusingwebapi.Models.Color;
using crudoperationusingwebapi.Models.Product;
using crudoperationusingwebapi.Models.Size;
using crudoperationusingwebapi.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
public class ProductController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly Credentials _credentials = new Credentials();
    private readonly IWebHostEnvironment _env;
    public ProductController(IHttpClientFactory httpClientFactory, IWebHostEnvironment env)
    {
        _httpClientFactory = httpClientFactory;
        _env = env;
    }
    private async Task<List<SelectListItem>> GetCategories()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync("https://localhost:7057/api/Categories/GetAllCategories");

        if (response.IsSuccessStatusCode)
        {
            // 1. Map to the ServiceResponse wrapper
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<Category>>>();

            // 2. Extract the Data list from the wrapper
            if (result != null && result.Data != null)
            {
                return result.Data.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(), // Ensure this matches your Category class property
                    Text = c.Name
                }).ToList();
            }
        }
        return new List<SelectListItem>();
    }
    private async Task<List<SelectListItem>> GetColors()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync("https://localhost:7057/api/Color/GetAllColor");

        if (response.IsSuccessStatusCode)
        {
            // 1. Map to the ServiceResponse wrapper because the API returns an object {}
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<ColorDTO>>>();

            // 2. Check if result and result.Data are not null
            if (result != null && result.Data != null)
            {
                return result.Data.Select(c => new SelectListItem
                {
                    Value = c.ColorId.ToString(),
                    Text = $"{c.ColorName} ({c.ColorCode})"
                }).ToList();
            }
        }

        return new List<SelectListItem>();
    }
    private async Task<List<SelectListItem>> GetSizes()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync("https://localhost:7057/api/Size/GetAllSize");

        if (response.IsSuccessStatusCode)
        {
            // 1. Read as the Wrapper object instead of a direct List
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<SizeDTO>>>();

            // 2. Access the .Data property which contains the actual list
            if (result?.Data != null)
            {
                return result.Data.Select(s => new SelectListItem
                {
                    Value = s.SizeId.ToString(),
                    Text = s.SizeName
                }).ToList();
            }
        }
        return new List<SelectListItem>();
    }
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new ProductCreateDto
        {
            Categories = await GetCategories(),
            Colors = await GetColors(),
            Sizes = await GetSizes()
        };

        return View(model);
    } 
    [HttpPost]
    public async Task<IActionResult> Index(ProductCreateDto model)
    {
        var token = HttpContext.Session.GetString("AuthToken");
        var email = HttpContext.Session.GetString("Email");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var content = new MultipartFormDataContent();

        // 1. Basic Properties
        content.Add(new StringContent(model.Name ?? ""), "Name");
        content.Add(new StringContent(model.Description ?? ""), "Description");
        content.Add(new StringContent(model.CategoryId.ToString()), "CategoryId");
        content.Add(new StringContent(model.DiscountPercentage.ToString()), "DiscountPercentage");
        content.Add(new StringContent(email ?? "System"), "EntryBy");
        content.Add(new StringContent(DateTime.Now.ToString("yyyy-MM-dd")), "EntryDate");

        // 2. Variants and Images
        for (int i = 0; i < model.Variants.Count; i++)
        {
            var variant = model.Variants[i];
            content.Add(new StringContent(variant.ColorId.ToString()), $"Variants[{i}].ColorId");
            content.Add(new StringContent(variant.SizeId.ToString()), $"Variants[{i}].SizeId");
            content.Add(new StringContent(variant.Price.ToString()), $"Variants[{i}].Price");
            content.Add(new StringContent(variant.StockQuantity.ToString()), $"Variants[{i}].StockQuantity");

            if (variant.ImageUrls != null)
            {
                foreach (var img in variant.ImageUrls)
                {
                    // Open stream and add directly to content
                    var stream = img.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(img.ContentType);

                    // IMPORTANT: The name must match the API's property name exactly
                    content.Add(fileContent, $"Variants[{i}].Images", img.FileName);
                }
            }
        }

        // 3. SEND ONLY ONCE
        var response = await client.PostAsync("https://localhost:7057/api/Products/CreateProductWithVariants", content);

        if (!response.IsSuccessStatusCode)
        {
            var errorJson = await response.Content.ReadAsStringAsync();
            // Repopulate dropdowns for the view
            model.Categories = await GetCategories();
            model.Colors = await GetColors();
            model.Sizes = await GetSizes();

            ModelState.AddModelError("", $"API Error: {errorJson}");
            return View(model);
        }

        return RedirectToAction("ProductList");
    }    
    [HttpGet]
    public async Task<IActionResult> ProductList(string searchTerm, int pageNumber = 1, int pageSize = 10)
    {
        var token = HttpContext.Session.GetString("AuthToken");
        if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Customer");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Append searchTerm to the API call
        var url = $"https://localhost:7057/api/Products/GetAllProducts?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}";

        var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode) return View(new PaginatedProductViewModel());

        var json = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonConvert.DeserializeObject<ApiResponse<PaginatedProductViewModel>>(json);

        // Keep the searchTerm in ViewData so the search box stays filled
        ViewData["CurrentSearch"] = searchTerm;

        return View(apiResponse?.Data ?? new PaginatedProductViewModel());
    }
    
    [HttpGet] //getproductbyId
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient();

        // 1. Fetch the Product Data
        var productResponse = await client.GetAsync($"https://localhost:7057/api/Products/GetProductById/{id}");
        if (!productResponse.IsSuccessStatusCode) return NotFound();

        var productJson = await productResponse.Content.ReadAsStringAsync();
        var apiResponse = JsonConvert.DeserializeObject<ApiResponse<ProductUpdateDTO>>(productJson);
        var product = apiResponse?.Data;

        if (product == null) return NotFound();

        // Assuming your API has endpoints for these
        product.Categories = await GetCategories();
        product.Colors = await GetColors();
        product.Sizes = await GetSizes();


        return View(product);
    }
    [HttpPost] //updateproductbyId
    public async Task<IActionResult> Details(ProductUpdateDTO model)
    {
        var client = _httpClientFactory.CreateClient();
        string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/variant-images");

        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

        try
        {
            // 1. Process Image Replacements
            if (model.Variants != null)
            {
                for (int i = 0; i < model.Variants.Count; i++)
                {
                    for (int j = 0; j < model.Variants[i].ImageUrls.Count; j++)
                    {
                        var file = Request.Form.Files[$"replace_file_{i}_{j}"];
                        if (file != null && file.Length > 0)
                        {
                            // Delete old physical file
                            string oldUrl = model.Variants[i].ImageUrls[j];
                            if (!string.IsNullOrEmpty(oldUrl))
                            {
                                string oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldUrl.TrimStart('/'));
                                if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                            }

                            // Save new physical file
                            string newFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                            using (var stream = new FileStream(Path.Combine(uploadPath, newFileName), FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            model.Variants[i].ImageUrls[j] = "/variant-images/" + newFileName;
                        }
                    }
                }
            }

            // 2. Fetch Lookups to satisfy API [Required] validation
            var categoryList = await GetCategories();
            var colorList = await GetColors();
            var sizeList = await GetSizes();

            // 3. Map to the structure the API expects with hydrated names
            var updateDto = new
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                DiscountPercentage = (int)model.DiscountPercentage,
                CategoryId = model.CategoryId,
                // Find the category text by the ID
                CategoryName = categoryList.FirstOrDefault(c => c.Value == model.CategoryId.ToString())?.Text ?? "Default",
                UpdateBy = User.Identity?.Name ?? "Admin",
                UpdateDate = DateTime.UtcNow,
                Variants = model.Variants?.Select(v => new {
                    v.ColorId,
                    v.SizeId,
                    v.Price,
                    v.StockQuantity,
                    Images = v.ImageUrls,
                    // Hydrate Variant names from the lookup lists
                    ColorName = colorList.FirstOrDefault(c => c.Value == v.ColorId.ToString())?.Text ?? "N/A",
                    ColorCode = "#000000", // Optional: Update if your Color lookup has codes
                    SizeName = sizeList.FirstOrDefault(s => s.Value == v.SizeId.ToString())?.Text ?? "N/A"
                }).ToList()
            };

            // 4. Call Web API
            var response = await client.PutAsJsonAsync("https://localhost:7057/api/Products/UpdateProduct", updateDto);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            // Handle Errors
            var errorBody = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {errorBody}");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "System Error: " + ex.Message);
        }

        // Re-populate dropdowns for the View if we return due to error
        model.Categories = await GetCategories();
        model.Colors = await GetColors();
        model.Sizes = await GetSizes();

        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> ProductByCategory()
    {
        var token = HttpContext.Session.GetString("AuthToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Customer");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var categoryResponse = await client.GetAsync("https://localhost:7057/api/Categories/GetAllCategories");

        var model = new ProductsByCategory();

        if (categoryResponse.IsSuccessStatusCode)
        {
            var json = await categoryResponse.Content.ReadAsStringAsync();
            var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Category>>>(json);

            if (apiResponse?.Data != null)
            {
                model.Categories = apiResponse.Data
                    .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                    .ToList();
            }
        }

        model.Products = new List<Product>(); // no products initially

        return View(model);
    }
    // Receive selected category id and load products
    
}
