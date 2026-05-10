using Agentic_CrmHubspot.model;
using Agentic_CrmHubspot.Plugins;
using Agentic_CrmHubspot.service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using System.Security.Claims;

namespace Agentic_CrmHubspot.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/chat")]
    public class ChatController : Controller
    {
        private readonly KernelService _kernelservice;
        private readonly ResumeUploadPlugin _resumeUploadPlugin;

        public ChatController(KernelService kernelservice, ResumeUploadPlugin resumeUploadPlugin)
        {
            _kernelservice = kernelservice;
            _resumeUploadPlugin = resumeUploadPlugin;
        }

        [HttpPost("stream")]
        public async Task Stream([FromBody] ChatRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    Response.StatusCode = 401;
                    await Response.WriteAsync("User not authenticated");
                    return;
                }
                Response.StatusCode = 200;
                Response.ContentType = "text/plain"; // IMPORTANT

                await foreach (var chunk in _kernelservice.ASKAsync(request.Message))
                {
                    await Response.WriteAsync(chunk);
                    await Response.Body.FlushAsync(); // 🔥 MUST
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                await Response.WriteAsync($"Error: {ex.Message}");

            }
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
               return Unauthorized("User not authenticated");
            }
            if (file == null || file.Length == 0)
                return BadRequest("File missing");

                Response.StatusCode = 200;
            Response.ContentType = "text/plain"; // IMPORTANT

            //await foreach (var chunk in await _kernelservice.ParseResumeDetails(file))
            //{
            //    await Response.WriteAsync(chunk);
            //    await Response.Body.FlushAsync(); // 🔥 MUST
            //}
            var result = await _resumeUploadPlugin.UploadResumeAndCreateContact(file);

            return Ok(result);
        }
    }
}
