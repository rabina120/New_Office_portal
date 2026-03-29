using crudoperationusingwebapi.Models;
using crudoperationusingwebapi.Models.Address;
using crudoperationusingwebapi.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Protocol;
using System.Net;
using System.Security.Policy;
using System.Text;

namespace crudoperationusingwebapi.Controllers
{
    public class CustomersController : Controller
    {
        private HttpClient client = new HttpClient();
        private readonly Credentials _credentials = new Credentials();
        [HttpGet]
        public IActionResult Index()
        {
            List<Customers> students = new List<Customers>();
            HttpResponseMessage response = client.GetAsync(requestUri: _credentials.Customerurl).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result; //json store cha yas ma
                var data = JsonConvert.DeserializeObject<Customers>(result);
                if (data != null)
                {
                    students.Add(data);
                }

            }

            return View(students);
             
        }
        
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Customers customers)
        {
            var data = JsonConvert.SerializeObject(customers);
            var content = new StringContent(data, Encoding.UTF8, "application/json");
            using var client = new HttpClient();
            var credentials = new Credentials();

            var response = await client.PostAsync(credentials.Customerurl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Registerd Successfully";
                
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
                        TempData["Failed"] = $"Login failed: {error}";
                    }
                }
                //else
                //{
                //    ModelState.AddModelError("", "Login failed: Unknown error.");
                //}
            }
            catch (Exception)
            {
                ModelState.AddModelError("", $"Login failed: Could not parse error response.");
            }
            return View(customers);
        }

        //    [HttpPost]
        //    public async Task<IActionResult> Index(PaymentModel paymentModel)
        //    {
        //        var paymentDto = new PaymentDto
        //        {
        //            module_id = paymentModel.module_id,
        //            submodule_id = paymentModel.submodule_id,
        //            TXNID = paymentModel.TXNID,
        //            TranDescription = paymentModel.TranDescription,
        //            Amount = paymentModel.Amount,
        //            ReturnUrl = paymentModel.ReturnUrl
        //        };

        //        var json = JsonConvert.SerializeObject(paymentDto);

        //        // Your encryption key
        //        var encryptionKey = "123456789";

        //        // Encrypt JSON
        //        var encryptedPayload = EncryptString(json, encryptionKey);

        //        // Create a dictionary or form content with 'payload' and 'initiator'
        //        var formData = new Dictionary<string, string>
        //{
        //    { "payload", encryptedPayload },
        //    { "initiator", "1" }
        //};

        //        var content = new FormUrlEncodedContent(formData);

        //        using var client = new HttpClient();
        //        var response = await client.PostAsync("https://localhost:7213", content);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            TempData["Success"] = "SUBMITTED";
        //            return RedirectToAction("Index");
        //        }

        //        var errorMsg = await response.Content.ReadAsStringAsync();
        //        ModelState.AddModelError("", $"Registration failed: {errorMsg}");
        //        return View(paymentModel);
        //    }


        public IActionResult loginCustomer()
        {
            return View();
        }

 


        [HttpPost]
    
        public async Task<IActionResult> loginCustomer(LoginDTO loginDTO)
        {
            var json = JsonConvert.SerializeObject(loginDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var client = new HttpClient();
            var credentials = new Credentials();
            var response = await client.PostAsync(credentials.Loginurl, content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();

                var loginResponseWrapper = JsonConvert.DeserializeObject<LoginResponseWrapper>(responseBody);
                var loginResponse = loginResponseWrapper?.Data;

                if (loginResponse != null)
                {
                    HttpContext.Session.SetString("UserEmail", loginDTO.Email);
                    HttpContext.Session.SetString("AuthToken", loginResponse.token);
                    HttpContext.Session.SetInt32("CustomerId", loginResponse.CustomerId);
                    TempData["Success"] = "Login successful!";
                    return RedirectToAction("Dashboard", "Customers");
                }

                // ✅ Save Email, Token, and CustomerId in Session
                //HttpContext.Session.SetString("UserEmail", loginDTO.Email);
                //HttpContext.Session.SetString("AuthToken", loginResponse.token);
                //HttpContext.Session.SetInt32("CustomerId", loginResponse.CustomerId);

                //TempData["Success"] = "Login successful!";
                //return RedirectToAction("Dashboard", "Customers");
            }

            // 🔻 Handle failed login
            var errorMsg = await response.Content.ReadAsStringAsync();

            try
            {
                var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
                if (errorResponse?.Errors != null)
                {
                    foreach (var error in errorResponse.Errors)
                    {
                        TempData["Failed"] = $"Login failed: {error}";
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", $"Login failed: Could not parse error response.");
            }

            return View(loginDTO);
        }
        //public async Task<IActionResult> loginCustomer(LoginDTO loginDTO)
        //{
        //    var json = JsonConvert.SerializeObject(loginDTO);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");

        //    using var client = new HttpClient();
        //    var credentials = new Credentials();
        //    var response = await client.PostAsync(credentials.Loginurl, content);

        //    if (response.IsSuccessStatusCode)
        //    {
        //        HttpContext.Session.SetString("UserEmail", loginDTO.Email);
        //        //HttpContext.Session.SetString("CustomerId", loginDTO.CustomerId);
        //        TempData["Success"] = "Login successful!";
        //        TempData["LoginEmail"] = loginDTO.Email; // store email temporarily
        //        //TempData["CustomerId"] = loginDTO.CustomerId;
        //        return RedirectToAction("Dashboard", "Customers");
        //    }

        //    var errorMsg = await response.Content.ReadAsStringAsync();

        //    //ModelState.AddModelError("", $"Login failed: {errorMsg.get()}");
        //    //return View(loginDTO);
        //    try
        //    {
        //        var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(errorMsg);
        //        if (errorResponse?.Errors != null)
        //        {
        //            foreach (var error in errorResponse.Errors)
        //            {
        //                //ModelState.AddModelError("", $"Login failed: {error}");
        //                TempData["Failed"] = $"Login failed: {error}";
        //            }
        //        }
        //        //else
        //        //{
        //        //    ModelState.AddModelError("", "Login failed: Unknown error.");
        //        //}
        //    }
        //    catch (Exception)
        //    {
        //        ModelState.AddModelError("", $"Login failed: Could not parse error response.");
        //    }
        //    return View(loginDTO);
        //}

        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("loginCustomer");
            }

            ViewBag.Email = email;
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("loginCustomer", "Customers");
        }
    }
}
