using crudoperationusingwebapi.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace crudoperationusingwebapi.Controllers
{
    public class StudentController : Controller
    {
        private string url = "https://localhost:7168/api/StudentAPI/2";
        private HttpClient client= new HttpClient();
        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                 string result =response.Content.ReadAsStringAsync().Result; //json store cha yas ma
                 var data = JsonConvert.DeserializeObject<Student>(result);
                if (data != null)
                {
                    students.Add(data);
                }
                
            }
            
            return View(students);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student std)
        {
            var data = JsonConvert.SerializeObject(std);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://localhost:7168/api/StudentAPI", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["insert_Message"] = "Student Added...";
                return RedirectToAction("Text");
            }

            return View();
        }

    }
}
