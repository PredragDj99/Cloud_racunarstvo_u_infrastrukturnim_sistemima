namespace LLMServiceStateless
{
    public class Request
    {
        public Request(string question, string fileName)
        {
            Question = question;
            FileName = fileName;
        }
        public Request() { }
        public string Question { get; set; }
        public string FileName { get; set; }
    }
}
