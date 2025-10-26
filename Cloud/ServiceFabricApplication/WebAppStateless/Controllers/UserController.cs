using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using WebAppStateless.Models;

namespace WebAppStateless.Controllers
{
    public class UserController : Controller
    {

        private readonly HttpClient httpClient;

        public UserController(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            User user = new User(username, password);
            var content = new StringContent(JsonSerializer.Serialize(user), Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("http://localhost:8536/api/database/login", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "File");
            }

            ViewBag.Error = "Wrong username or password!";
            return View("Index");
        }
    }
}
