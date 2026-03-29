using crudoperationusingwebapi.Models.Address;

using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

using crudoperationusingwebapi.Utilities;
using crudoperationusingwebapi.Models.Cards;
using crudoperationusingwebapi.Models;
using crudoperationusingwebapi.Models.Order;

namespace crudoperationusingwebapi.Controllers
{
    public class OrderController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBaseUrl = "https://localhost:7057/"; // Replace with your actual API URL

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired. Please log in.";
                return RedirectToAction("Login", "Customer");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Fetch cart details
            var cartResponse = await client.GetAsync($"{ApiBaseUrl}api/Carts/GetCart/{customerId}");
            if (!cartResponse.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to load cart for checkout.";
                return RedirectToAction("CartList", "Card");
            }
            var cartJson = await cartResponse.Content.ReadAsStringAsync();
            var cartResult = JsonConvert.DeserializeObject<ApiResponse<CartResponseDTO>>(cartJson);

            if (cartResult.Data == null || !cartResult.Data.CartItems.Any())
            {
                TempData["Failed"] = "Your cart is empty. Please add items to proceed to checkout.";
                return RedirectToAction("CartList", "Card");
            }

            // Fetch customer's addresses
            var addressResponse = await client.GetAsync($"{ApiBaseUrl}api/Addresses/GetAddressesByCustomer/{customerId}");
            var addressJson = await addressResponse.Content.ReadAsStringAsync();
            var addressResult = JsonConvert.DeserializeObject<ApiResponse<List<AddressModel>>>(addressJson);

            var checkoutVm = new CheckoutViewModel
            {
                Cart = cartResult.Data,
                Addresses = addressResult.Data ?? new List<AddressModel>()
            };

            return View(checkoutVm);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(int selectedShippingAddressId, int BillingAddressId, OrderItem orderItem)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired. Please log in.";
                return RedirectToAction("Login", "Customer");
            }

            var placeOrderDto = new OrderCreateDTO
            {
                CustomerId = customerId.Value,
                ShippingAddressId = selectedShippingAddressId,
                BillingAddressId= BillingAddressId,
                //OrderItem = orderItem

            };

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var jsonContent = new StringContent(JsonConvert.SerializeObject(placeOrderDto), Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{ApiBaseUrl}api/Orders/CreateOrder", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Failed to place order.";
                return RedirectToAction("Checkout");
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<OrderResponseDTO>>(json);

            TempData["Success"] = "Order placed successfully! Order ID: " + result.Data.Id;
            return RedirectToAction("OrderConfirmation", new { orderId = result.Data.Id });
        }

        [HttpGet]
        public IActionResult OrderConfirmation(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}