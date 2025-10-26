using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System.Reflection.PortableExecutable;
using System.Text;

namespace LLMServiceStateless
{
    public class PDFReader
    {
        public static string ReadPdfText(string path)
        {
            if (!File.Exists(path))
                return string.Empty;

            var sb = new StringBuilder();

            using (var reader = new PdfReader(path))
            {
                int numPages = reader.NumberOfPages;

                for (int i = 1; i <= numPages; i++)
                {
                    // iTextSharp ima parser za izdvajanje teksta sa strane
                    string pageText = PdfTextExtractor.GetTextFromPage(reader, i, new LocationTextExtractionStrategy());

                    if (!string.IsNullOrWhiteSpace(pageText))
                    {
                        sb.AppendLine(pageText.Trim());
                    }
                }
            }

            return sb.ToString();
        }
    }
}
