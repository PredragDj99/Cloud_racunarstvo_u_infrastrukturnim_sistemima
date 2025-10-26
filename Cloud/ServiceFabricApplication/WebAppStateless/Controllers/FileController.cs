using Library;
using Library.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.ServiceFabric.Services.Client;
using Microsoft.ServiceFabric.Services.Remoting.Client;
using Microsoft.ServiceFabric.Services.Remoting.V2.FabricTransport.Client;
using System.IO;
using System.Net.Http;
using WebAppStateless.Models;

namespace WebAppStateless.Controllers
{
    public class FileController : Controller
    {
        private readonly IDocumentService proxy;
        private readonly string uploadPath = @"D:\CloudProjekat";

        /*      Remoting V1 - ne radi jer mi nece iTextSharp7 ili tako nesto. Verzija 5 prolazi
         *      
        public FileController()
        {
            // Kreiranje remoting proxy-ja
            proxy = ServiceProxy.Create<IDocumentService>(
                new System.Uri("fabric:/ServiceFabricApplication/DocumentServiceStateful"));
        }
        */

        public FileController()
        {
            // Remoting V2 
            var proxyFactory = new ServiceProxyFactory(
                c => new FabricTransportServiceRemotingClientFactory());

            proxy = proxyFactory.CreateServiceProxy<IDocumentService>(
                new Uri("fabric:/ServiceFabricApplication/DocumentServiceStateful"),
                new ServicePartitionKey(0),
                listenerName: "MyListener");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var files = await proxy.GetFilesAsync();
            return View(files);
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                // Folder je dodat zbog milion bagova prilikom pokretanja (OneDrive, s u nazivu...)

                var uploadPath = @"D:\CloudProjekat";
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Slanje podataka u stateful servis preko remoting-a
                await proxy.AddFileAsync(file.FileName, filePath);

                ViewBag.Message = "Fajl uspešno sačuvan i registrovan u stateful servisu!";
            }
            else
            {
                ViewBag.Message = "Nijedan fajl nije izabran.";
            }

            var allFiles = await proxy.GetFilesAsync();

            return View("Index", allFiles);
        }

        [HttpPost]
        public async Task<IActionResult> Analyze(string question, string fileName=null)
        {
            // Poziv za LLM API
            var httpClient = new HttpClient();

            var requestBody = new
            {
                Question = question,
                FileName = fileName ?? string.Empty
            };
            var response = await httpClient.PostAsJsonAsync("http://localhost:8513/api/llm/analyze", requestBody);
            var answer = await response.Content.ReadAsStringAsync();

            ViewBag.Answer = answer;

            var allFiles = Directory.GetFiles(@"D:\CloudProjekat")
                .Select(f => new FileItem(Path.GetFileName(f), f))
                .ToList();

            return View("Index", allFiles);
        }
    }
}
