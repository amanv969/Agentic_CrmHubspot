using Agentic_CrmHubspot.service;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.SemanticKernel;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Agentic_CrmHubspot.Plugins
{
    public class ResumeUploadPlugin
    {
        private readonly KernelService _kernelService;
        private readonly ResumeParserService _resumeParserService;
        private readonly HubspotHelper_service _hubspotHelperService;
        public ResumeUploadPlugin(KernelService kernelService, ResumeParserService resumeParserService,HubspotHelper_service helper_Service)
        {
            _kernelService = kernelService;
            _resumeParserService = resumeParserService;
            _hubspotHelperService = helper_Service;
        }

        [KernelFunction("upload_file")]
        public async Task<string> UploadResumeAndCreateContact(IFormFile file)
        {
            try
            {
                // Step 1: Extract PDF text
                var resumeText = await _resumeParserService.ExtractTextFromResume(file);
                resumeText = Regex.Replace(resumeText, @"\s+", " ");
            // step 1.5: check if it is Resume or not
                //var isResume = await _kernelService.IsResume(resumeText);

                //if (!isResume)
                //{
                //    return "❌ This doesn't look like a resume." +

                //         "I found it is:" +
                //         "→ Invoice / Report / Random Document" +

                //         "Please upload a resume(CV).";
                //}
            // Step 2: Ask existing KernelService
            var json = await _kernelService.ParseResumeDetails(resumeText);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return "AI did not return any data";
                }

                // Remove markdown wrappers if present
                json = json.Replace("```json", "")
                           .Replace("```", "")
                           .Trim();

                if (!json.StartsWith("{"))
                {
                    return "Invalid AI response: " + json;
                }

                var parsed = JsonDocument.Parse(json);

                var email = parsed.RootElement.GetProperty("email").GetString();
                var firstname = parsed.RootElement.GetProperty("firstname").GetString();

                var lastname = parsed.RootElement.TryGetProperty("lastname", out var ln)
                    ? ln.GetString()
                    : "";

                var phone = parsed.RootElement.TryGetProperty("phone", out var ph)
                    ? ph.GetString()
                    : "";

                var company = parsed.RootElement.TryGetProperty("company", out var cp)
                    ? cp.GetString()
                    : "";

                // Step 3: Reuse existing contact creation
                 var contactId= await _hubspotHelperService.CreateContact(firstname, email, lastname, phone, company);

                // Step 4: Upload + associate
                var fileId = await _hubspotHelperService.UploadFileAsync(file);
                var associate =await _hubspotHelperService.Associatefilecontact(fileId, contactId);
                return $"✅ Candidate {firstname + " " + lastname} created successfully with resume and contactId is {contactId} and File Id is {fileId}.{associate}";
            }
            catch (Exception ex)
            {
                return $"Error processing resume: {ex.Message}";
            }
}

    }
}
