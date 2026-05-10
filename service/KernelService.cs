using Agentic_CrmHubspot.model;
using Agentic_CrmHubspot.Plugins;
using Google.Protobuf.WellKnownTypes;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Newtonsoft.Json;
using OpenAI.Chat;
using Org.BouncyCastle.Utilities;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;
using System.Text.Json; // Add this at the top if not already present

namespace Agentic_CrmHubspot.service
{
    public class KernelService
    {
        private static Kernel _kernel;

        public KernelService(IConfiguration config, HubSpotPlugin plugin)
        {
            var builder = Kernel.CreateBuilder();

            builder.AddOpenAIChatCompletion(
                modelId: config["OpenAI:Model"],
                apiKey: config["OpenAI:ApiKey"]
            );

            _kernel = builder.Build();

            _kernel.Plugins.AddFromObject(plugin, "Hubspot");
        }
        public async Task<bool> IsResume(string text)
        {
            var prompt = $@"
                            Classify if this document is a resume.

                            Return ONLY JSON:
                            {{{{ ""isResume"": true, ""confidence"": 85 }}}}

                            Text:
                            {text}
                            ";

            var response = await _kernel.InvokePromptAsync(prompt);
            var json = response.ToString();
            try
            {
                var result = System.Text.Json.JsonSerializer.Deserialize<ResumeCheck>(json);

                return result.isResume && result.confidence > 70;
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error parsing JSON: {ex.Message}");
                return false;
            }
        }
        public async Task<string> ParseResumeDetails(string resumeText)
        {
            var prompt = $@"
                    Extract candidate details from this resume.

                    STRICT RULES:
                    1. Return ONLY valid raw JSON
                    2. Do NOT add explanation
                    3. Do NOT add ```json
                    4. Do NOT add extra text

                    Return format:

                    {{
                      ""firstname"": """",
                      ""lastname"": """",
                      ""email"": """",
                      ""phone"": """",
                      ""company"": """"
                    }}

                    Resume:
                    {resumeText}
                    ";

            var result = await _kernel.InvokePromptAsync(prompt);
            //await foreach (var item in _kernel.InvokePromptStreamingAsync(prompt))
            //{
            //    yield return item.ToString();
            //}
            return result.ToString();
        }
        public async IAsyncEnumerable<string> ASKAsync(string userMessage)
        {
            var chat = _kernel.GetRequiredService<IChatCompletionService>();
            var history = new ChatHistory();
            history.AddSystemMessage("" +
                "You are an AI CRM assistant for HubSpot." +
                "Your job:" +
                "- Understand user requests" +
                "- Extract structured data" +
                "- Call the correct function when needed" +
                "Rules:" +
                "- If user wants to create/update/search contact → use functions" +
                "- Never guess missing required fields → ask user" +
                "- Be concise and professional" +
                "- Always confirm after action" +
                "- When calling functions, ALWAYS pass the userId parameter from context." +
                "Available variables:" +
                "userId" +
                "Examples:" +
                "User: Add Aman with email aman@gmail.com" +
                "→ call create_contact" +
                "For update_contact:"+
                "- Only update fields explicitly requested by the user"+
                "- Never ask for unnecessary fields"+
                "-If user says 'do not update phone', do not request phone"+
                "call updateFunction"+
                "User: Upload resume for Aman" +
                "→ call upload_file + associate_file");
            history.AddUserMessage(userMessage);
            
            var stream = chat.GetStreamingChatMessageContentsAsync(
                history,
                new OpenAIPromptExecutionSettings
                {
                    Temperature = 0,
                    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
                },
                //settings,
                _kernel
                // Removed the 4th argument; KernelArguments is not accepted here
            );

            await foreach (var chunk in stream)
            {
                if (!string.IsNullOrEmpty(chunk.Content))
                {
                    yield return chunk.Content;
                }
            }
        }



    }
}
