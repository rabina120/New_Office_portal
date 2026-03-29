using crudoperationusingwebapi.Models;
using crudoperationusingwebapi.Models.Category;
using crudoperationusingwebapi.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace crudoperationusingwebapi.Controllers
{
    public class CategoryController : Controller
    {
        private HttpClient client = new HttpClient();
        private readonly Credentials _credentials = new Credentials();
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(Category category)
        {
            var data=JsonConvert.SerializeObject(category);
            var content = new StringContent(data, Encoding.UTF8, "application/json");
            using var client = new HttpClient();
            var credentials = new Credentials();

            var response = await client.PostAsync(credentials.Categoryurl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Category Added!";

            }
            var errorMsg = await response.Content.ReadAsStringAsync();
            try
            {
                var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
                if (errorResponse?.Errors != null)
                {
                    foreach (var error in errorResponse.Errors)
                    {
                        //ModelState.AddModelError("", $"Login failed: {error}");
                        TempData["Failed"] = $"Not Added: {error}";
                    }
                }
                
            }
            catch (Exception)
            {
                ModelState.AddModelError("", $"Not Added: Could not parse error response.");
            }
            return View(category);
           
        }

        public IActionResult Getdetails()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Getdetails(Category category)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            List<Category> categories = new List<Category>();

            HttpResponseMessage response = client.GetAsync(_credentials.GetAllCategoryurl).Result;

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;

                // Deserialize using your ApiResponse<List<Category>> wrapper
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Category>>>(result);

                if (apiResponse?.Data != null)
                {
                    categories = apiResponse.Data;
                }
            }

            return View(categories);
        }


        public IActionResult Edit(int id)
        {
            var response = client.GetAsync($"{_credentials.GetByIdCategoryurl}/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<Category>>(result);

                if (apiResponse?.Data != null)
                {
                    return View(apiResponse.Data);
                }
            }

            TempData["Failed"] = "Failed to load category.";
            return RedirectToAction("Getdetails");
        }

        [HttpPost]

        [HttpPost]
        public async Task<IActionResult> Edit(Category category)
        {
            var data = JsonConvert.SerializeObject(category);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            using var client = new HttpClient();

            var response = await client.PutAsync(_credentials.UpdateCategoryurl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Category updated successfully!";
                return RedirectToAction("Getdetails");
            }

            var errorMsg = await response.Content.ReadAsStringAsync();
            try
            {
                var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
                if (errorResponse?.Errors != null)
                {
                    foreach (var error in errorResponse.Errors)
                    {
                        TempData["Failed"] = $"Update Failed: {error}";
                    }
                }
            }
            catch
            {
                TempData["Failed"] = "Update Failed: Could not parse error response.";
            }

            return View(category);
        }

        public IActionResult EditById(int id)
        {
            var response = client.GetAsync($"{_credentials.GetByIdCategoryurl}/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<Category>>(result);

                if (apiResponse?.Data != null)
                {
                    return View(apiResponse.Data); // Return view with category details
                }
            }

            TempData["Failed"] = "Failed to load category.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            using var client = new HttpClient();
            var response = await client.DeleteAsync($"{_credentials.DeleteByIdCategoryurl}/{id}");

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
