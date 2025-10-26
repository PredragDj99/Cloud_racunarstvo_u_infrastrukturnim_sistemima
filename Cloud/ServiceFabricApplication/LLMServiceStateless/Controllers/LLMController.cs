using OpenAI;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;

namespace LLMServiceStateless.Controllers
{
    [ApiController]
    [Route("api/llm")]
    public class LLMController : ControllerBase
    {
        private readonly ChatClient chatClient;
        public LLMController(IConfiguration configuration)
        {
            var apiKey = configuration["OpenAI:ApiKey"];
            chatClient = new ChatClient("gpt-4o-mini", apiKey);
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] Request request)
        {
            string folderPath = @"D:\CloudProjekat";

            List<string> filesToRead;
            if (request.FileName != null && request.FileName != "")
            {
                filesToRead = new List<string> { Path.Combine(folderPath, request.FileName) };
            }
            else
            {
                filesToRead = Directory.GetFiles(folderPath).ToList();
            }
            
            var filesText = filesToRead
                .Select(f =>
                {
                    var ext = Path.GetExtension(f).ToLower();
                    return ext switch
                    {
                        ".txt" => System.IO.File.ReadAllText(f),
                        ".docx" => DOCXReader.ReadDocxText(f),
                        ".pdf" => PDFReader.ReadPdfText(f),
                        _ => ""
                    };
                })
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Aggregate((a, b) => a + "\n" + b);

            var prompt = $"Content:\n{filesText}\n\nQuestion: {request.Question}";

            ChatCompletion chatResult = await chatClient.CompleteChatAsync(prompt);
            string answer = chatResult.Content[0].Text;

            return Ok(answer ?? "Model nije vratio odgovor.");
        }
    }
}
