using crudoperationusingwebapi.Models;
using crudoperationusingwebapi.Models.Address;
using crudoperationusingwebapi.Models.Category;
using crudoperationusingwebapi.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace crudoperationusingwebapi.Controllers
{
    public class AddressController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public AddressController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(AddressModel addressModel)
        {
            Credentials credentials = new Credentials();

            var token = HttpContext.Session.GetString("AuthToken");
            // var CustomerId = HttpContext.Session.Set("CustomerId", BitConverter.GetBytes(customerId));

            int? customerIdNullable = HttpContext.Session.GetInt32("CustomerId");


            if (customerIdNullable.HasValue)
            {
                addressModel.CustomerId = customerIdNullable.Value;
            }
            else
            {
                ModelState.AddModelError("", "Customer ID is missing or invalid.");
                return View(addressModel);
            }

            if (string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired. Please log in again.";
                return RedirectToAction("Customer", "Login");
            }
            
            // ✅ Set CustomerId before serialization
            //addressModel.CustomerId = customerId.ToString();

            var data = JsonConvert.SerializeObject(addressModel); // ✅ Now includes CustomerId
            Console.WriteLine(data);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await httpClient.PostAsync(credentials.CreateAddressUrl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Address"] = "Address Added";
                return RedirectToAction("Index", "Customer");
            }

            var errorMsg = await response.Content.ReadAsStringAsync();

            try
            {
                var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
                if (errorResponse?.Errors != null)
                {
                    foreach (var error in errorResponse.Errors)
                    {
                        TempData["Failed"] = $"Not Added: {error}";
                    }
                }
            }
            catch
            {
                TempData["Failed"] = "Not Added: Could not parse error response.";
            }

            return View(addressModel);
        }

        //public async Task<IActionResult> Index(AddressModel addressModel)
        //{
        //    //HttpClient httpClient=new HttpClient();
        //    Credentials credentials = new Credentials();
        //    addressModel.CustomerId = int.Parse(CustomerId);
        //    var data=JsonConvert.SerializeObject(addressModel);
        //    var content = new StringContent(data, Encoding.UTF8, "application/json");
        //    var token = HttpContext.Session.GetString("AuthToken");
        //    var CustomerId = HttpContext.Session.GetString("CustomerId");


        //    if (string.IsNullOrEmpty(token))
        //    {
        //        TempData["Failed"] = "Session expired. Please log in again.";
        //        return RedirectToAction("Customer", "Login");
        //    }

        //    HttpClient httpClient = new HttpClient();
        //    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token); // ✅ Add token

        //    var response = await httpClient.PostAsync(credentials.CreateAddressUrl, content);
        //    if (response.IsSuccessStatusCode) {
        //        TempData["Address"] = "Address Added";
        //    }
        //    var errorMsg = await response.Content.ReadAsStringAsync();
        //    try
        //    {
        //        var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
        //        if (errorResponse?.Errors != null)
        //        {
        //            foreach (var error in errorResponse.Errors)
        //            {
        //                //ModelState.AddModelError("", $"Login failed: {error}");
        //                TempData["Failed"] = $"Not Added: {error}";
        //            }
        //        }

        //    }
        //    catch (Exception)
        //    {
        //        ModelState.AddModelError("", $"Not Added: Could not parse error response.");
        //    }
        //    return View(addressModel);
        //}


        public async Task<IActionResult> AddressList()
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

            var response = await client.GetAsync($"https://localhost:7057/api/Addresses/GetAddressesByCustomer/{customerId}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Could not fetch addresses.";
                return View(new List<AddressModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<List<AddressModel>>>(json);

            return View(result.Data);
        }
        [HttpGet]
   
        public async Task<IActionResult> Edit(int id)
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

            var response = await client.GetAsync($"https://localhost:7057/api/Addresses/GetAddressById/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Could not fetch address.";
                return View(new AddressModel()); // ✅ NOT a List
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<AddressModel>>(json);

            return View(result.Data); // ✅ Single object
        }


        [HttpPost]
      
        public async Task<IActionResult> Edit(int id,AddressModel addressModel)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var token = HttpContext.Session.GetString("AuthToken");

            if (customerId == null || string.IsNullOrEmpty(token))
            {
                TempData["Failed"] = "Session expired.";
                return RedirectToAction("Login", "Customer");
            }

            var data = JsonConvert.SerializeObject(addressModel);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PutAsync("https://localhost:7057/api/Addresses/UpdateAddress", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Could not update address.";
                return View(addressModel); // ✅ return same model back
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<AddressModel>>(json);

            TempData["Success"] = "Address updated successfully.";
            return RedirectToAction("Index"); // Or redirect to some success page
        }
        [HttpGet]
        public async Task< IActionResult> Delete(int Id)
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

            var response = await client.GetAsync($"https://localhost:7057/api/Addresses/GetAddressById/{Id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Failed"] = "Could not fetch address.";
                return View(new AddressModel()); // ✅ NOT a List
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<AddressModel>>(json);

            return View(result.Data);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int Id, AddressModel addressModel)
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

            var response = await client.DeleteAsync($"https://localhost:7057/api/Addresses/DeleteAddress/{Id}" );

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Category deleted successfully!";
            }
            else
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                try
                {
                    var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
                    if (errorResponse?.Errors != null)
                    {
                        foreach (var error in errorResponse.Errors)
                        {
                            TempData["Failed"] = $"Delete Failed: {error}";
                        }
                    }
                }
                catch
                {
                    TempData["Failed"] = "Delete Failed: Could not parse error response.";
                }
            }

            return RedirectToAction("Index");
        }

    }
}
