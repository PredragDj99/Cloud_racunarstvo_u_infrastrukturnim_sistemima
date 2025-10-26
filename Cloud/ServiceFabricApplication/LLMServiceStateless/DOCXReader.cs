using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace LLMServiceStateless
{
    public class DOCXReader
    {
        public static string ReadDocxText(string path)
        {
            using var doc = WordprocessingDocument.Open(path, false);
            return string.Join("\n", doc.MainDocumentPart.Document.Body.Elements<Paragraph>().Select(p => p.InnerText));
        }
    }
}
