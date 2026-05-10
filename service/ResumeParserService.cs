using Agentic_CrmHubspot.API;
using Agentic_CrmHubspot.Db_Context;
using DocumentFormat.OpenXml.Packaging;
using OpenAI.Chat;
using System.Text;
using UglyToad.PdfPig;

namespace Agentic_CrmHubspot.service
{
    public class ResumeParserService
    {
        private readonly IUserTokenService _userTokenService;
        private readonly AppDbContext _db;
        //private readonly HubSpotHelper _helper;
        public ResumeParserService(IUserTokenService userTokenService, AppDbContext db, HubSpotHelper helper)
        {
            _userTokenService = userTokenService;
            _db = db;
           // _helper = helper;
        }
        public async Task<string> ExtractTextFromResume(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (extension == ".pdf")
            {
                return await ExtractPdfText(file);
            }

            if (extension == ".docx")
            {
                return await ExtractDocxText(file);
            }

            throw new Exception("Only PDF and DOCX supported");
        }

        private async Task<string> ExtractPdfText(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var pdf = PdfDocument.Open(stream);

            var text = new StringBuilder();

            foreach (var page in pdf.GetPages())
            {
                text.AppendLine(page.Text);
            }

            return text.ToString();
        }

        private async Task<string> ExtractDocxText(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var memory = new MemoryStream();

            await stream.CopyToAsync(memory);
            memory.Position = 0;

            using var wordDoc =
                WordprocessingDocument.Open(memory, false);

            var bodyText = wordDoc.MainDocumentPart
                .Document
                .Body
                .InnerText;

            return bodyText;
        }
        

    }
}
