//using crudoperationusingwebapi.Models.Address;
//using crudoperationusingwebapi.Models.Cards;
//using crudoperationusingwebapi.Models.Product;
//using crudoperationusingwebapi.Utilities;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using System.Net.Http.Headers;
//using System.Text;

//namespace crudoperationusingwebapi.Controllers
//{
//    public class CardController : Controller
//    {
//        private readonly IHttpClientFactory _httpClientFactory;
//        public CardController(IHttpClientFactory httpClientFactory)
//        {
//            _httpClientFactory = httpClientFactory;
//        }
//        [HttpGet]
//        public async Task<IActionResult> Index(int id)
//        {
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            var token = HttpContext.Session.GetString("AuthToken");

//            if (customerId == null || string.IsNullOrEmpty(token))
//            {
//                TempData["Failed"] = "Session expired.";
//                return RedirectToAction("Login", "Customer");
//            }

//            var client = _httpClientFactory.CreateClient();
//            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

//            var response = await client.GetAsync($"https://localhost:7057/api/Products/GetProductById/{id}");

//            if (!response.IsSuccessStatusCode)
//            {
//                TempData["Failed"] = "Could not fetch addresses.";
//                return View(new ProductDto());
//            }

//            var json = await response.Content.ReadAsStringAsync();
//            var result = JsonConvert.DeserializeObject<ApiResponse<ProductDto>>(json);

//            return View(result.Data);
//        }

//        [HttpPost]
//        public async Task<IActionResult> AddToCart(Card card)
//        {
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            var token = HttpContext.Session.GetString("AuthToken");

//            if (customerId == null || string.IsNullOrEmpty(token))
//            {
//                TempData["Failed"] = "Session expired.";
//                return RedirectToAction("Login", "Customer");
//            }

//            card.CustomerId = customerId.Value;

//            var client = _httpClientFactory.CreateClient();
//            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

//            var jsonContent = new StringContent(JsonConvert.SerializeObject(card), Encoding.UTF8, "application/json");

//            var response = await client.PostAsync("https://localhost:7057/api/Cards/AddToCart", jsonContent);

//            if (!response.IsSuccessStatusCode)
//            {
//                TempData["Failed"] = "Failed to add to cart.";
//                return RedirectToAction("Index", "Product", new { id = card.ProductId }); // Go back to product page
//            }

//            TempData["Success"] = "Product added to cart!";
//            return RedirectToAction("CartList", "Card"); // Go to Cart Page
//        }
//        [HttpGet]
//        public async Task<IActionResult> CartList()
//        {
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            var token = HttpContext.Session.GetString("AuthToken");

//            var client = _httpClientFactory.CreateClient();
//            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

//            var response = await client.GetAsync($"https://localhost:7057/api/Cards/GetCart/{customerId}");

//            if (!response.IsSuccessStatusCode)
//            {
//                TempData["Failed"] = "Failed to load cart.";
//                return View(new List<Card>());
//            }

//            var json = await response.Content.ReadAsStringAsync();
//            var result = JsonConvert.DeserializeObject<ApiResponse<List<Card>>>(json);

//            return View(result.Data);
//        }

//        [HttpGet]

//        public async Task<IActionResult> Edit(int id)
//        {
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            var token = HttpContext.Session.GetString("AuthToken");

//            if (customerId == null || string.IsNullOrEmpty(token))
//            {
//                TempData["Failed"] = "Session expired.";
//                return RedirectToAction("Login", "Customer");
//            }

//            var client = _httpClientFactory.CreateClient();
//            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

//            var response = await client.GetAsync($"https://localhost:7057/api/Addresses/GetAddressById/{id}");

//            if (!response.IsSuccessStatusCode)
//            {
//                TempData["Failed"] = "Could not fetch address.";
//                return View(new AddressModel()); // ✅ NOT a List
//            }

//            var json = await response.Content.ReadAsStringAsync();
//            var result = JsonConvert.DeserializeObject<ApiResponse<AddressModel>>(json);

//            return View(result.Data); // ✅ Single object
//        }


//        [HttpPost]

//        public async Task<IActionResult> Edit(int id, CartItem card)
//        {
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            var token = HttpContext.Session.GetString("AuthToken");

//            if (customerId == null || string.IsNullOrEmpty(token))
//            {
//                TempData["Failed"] = "Session expired.";
//                return RedirectToAction("Login", "Customer");
//            }

//            var data = JsonConvert.SerializeObject(card);
//            var content = new StringContent(data, Encoding.UTF8, "application/json");

//            var client = _httpClientFactory.CreateClient();
//            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

//            var response = await client.PutAsync("https://localhost:7057/api/Carts/UpdateCartItem", content);

//            if (!response.IsSuccessStatusCode)
//            {
//                TempData["Failed"] = "Could not update address.";
//                return View(card); // ✅ return same model back
//            }

//            var json = await response.Content.ReadAsStringAsync();
//            var result = JsonConvert.DeserializeObject<ApiResponse<CartItem>>(json);

//            TempData["Success"] = "Address updated successfully.";
//            return RedirectToAction("Index"); // Or redirect to some success page
//        }
//    }
//}
using crudoperationusingwebapi.Models.Address;
using crudoperationusingwebapi.Models.Cards; // You might need a Card model for AddToCart
using crudoperationusingwebapi.Models.Product;
using crudoperationusingwebapi.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
 

namespace crudoperationusingwebapi.Controllers
{
    public class CardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBaseUrl = "https://localhost:7057/";

        public CardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Action to display a single product and add to cart form
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{ApiBaseUrl}api/Products/GetProductById/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Could not fetch product details.";
                return View(new ProductDto());
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<ProductDto>>(json);

            return View(result.Data);
        }

        // Action to add an item to the cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(Card card)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            // Your Card model needs to match the AddToCartDTO
            var addToCartDto = new Card
            {
                CustomerId = customerId.Value,
                ProductId = card.ProductId,
                Quantity = card.Quantity
            };

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var jsonContent = new StringContent(JsonConvert.SerializeObject(addToCartDto), Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{ApiBaseUrl}api/Carts/AddToCart", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to add to cart.";
                return RedirectToAction("Checkout", "Order", new { id = card.ProductId });
            }

            TempData["Success"] = "Product added to cart!";
            return RedirectToAction("CartList");
        }

        // Action to display the cart list
        [HttpGet]
        public async Task<IActionResult> CartList()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{ApiBaseUrl}api/Carts/GetCart/{customerId}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to load cart.";
                return View(new CartResponseDTO());
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<CartResponseDTO>>(json);

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, int quantity)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            var updateDto = new CartItem
            {
                CustomerId = customerId.Value,
                CartItemId = cartItemId,
                Quantity = quantity
            };

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var jsonContent = new StringContent(JsonConvert.SerializeObject(updateDto), Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"{ApiBaseUrl}api/Carts/UpdateCartItem", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to update cart item.";
            }

            return RedirectToAction("CartList");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            var removeDto = new CartItem
            {
                CustomerId = customerId.Value,
                CartItemId = cartItemId
            };

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiBaseUrl}api/Carts/RemoveCartItem");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent(JsonConvert.SerializeObject(removeDto), Encoding.UTF8, "application/json");

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to remove item from cart.";
            }
            else
            {
                TempData["Success"] = "Item removed from cart.";
            }

            return RedirectToAction("CartList");
        }

        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"{ApiBaseUrl}api/Carts/ClearCart?customerId={customerId}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to clear cart.";
            }
            else
            {
                TempData["Success"] = "Cart cleared successfully.";
            }

            return RedirectToAction("CartList");
        }
    }
}
