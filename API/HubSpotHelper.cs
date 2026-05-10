using Agentic_CrmHubspot.model;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MySqlX.XDevAPI;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Text.Json;

namespace Agentic_CrmHubspot.API
{
    public class HubSpotHelper
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://api.hubapi.com";
        public HubSpotHelper(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        
        private HttpClient GetClient(string accesstoken)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            return client;
        }
        // 1. Create contact
        public async Task<string> createContactAsync(string firstname, string email, string? lastname,  string? mobilephone, string? company, string accesstoken)
        {
            try
            { 
                var url = $"{_baseUrl}/crm/v3/objects/contacts";
                var payload = new
                {
                    properties = new
                    {
                        firstname = firstname,
                        lastname = lastname,
                        email = email,
                        phone = mobilephone,
                        company = company
                    }
                };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                using (var client = GetClient(accesstoken))
                {
                    var response = await client.PostAsync(url, content);
                    //return await response.Content.ReadAsStringAsync();
                    var result = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return "HubSpot Error: " + result;
                    }
                    //var properties=JsonConvert.DeserializeObject<HubSpotContactResponse>(result)?.properties;
                    var jsonDoc = JsonDocument.Parse(result);
                    if (jsonDoc.RootElement.TryGetProperty("id", out var idElement))
                    {
                        var id= idElement.GetString();
                        return $"{id}";
                    }

                    //if (result.Contains("already exists"))
                    //{
                    //    return await GetContactByEmail(email);
                    //}
                    else
                    {
                        Console.WriteLine("Unexpected response: " + result);
                        throw new Exception("HubSpot did not return ID");
                    }
                }
            }
            catch (Exception ex)
            {
                return "Exception: " + ex.Message;
            }
        }

        // 2. Update contract dates on a Contact
        public async Task<string> UpdateCustomeDatesAsync(string contactId,string phone, string startDate, string endDate,string accesstoken)
        {
            var url = $"{_baseUrl}/crm/v3/objects/contacts/{contactId}?idProperty=email";
            var properties = new Dictionary<string, object>();

            if (!string.IsNullOrEmpty(phone))
                properties.Add("phone", phone);

            if (!string.IsNullOrEmpty(startDate))
                properties.Add("contract_startdate", startDate);

            if (!string.IsNullOrEmpty(endDate))
                properties.Add("contract_enddate", endDate);

            if (!properties.Any())
                return "No fields provided for update.";

           

            using (var client = GetClient(accesstoken))
            {

                //var payload = new
                //{
                //    properties = new
                //    {
                //        contract_enddate = endDate,
                //        contract_startdate = startDate
                //    }
                //};
                var payload = new
                {
                    properties = properties
                };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
                request.Content = content;
                var response = await client.SendAsync(request);
                return await response.Content.ReadAsStringAsync();
            }
        }

        // 2. Upload signed contract file and return fileId
        //System.IO.Path.GetFileName(
        //public async Task<string> UploadContractFileAsync(string filePath,string contactId, string accessLevel)
        //    {
        //        using (var client = GetClient())
        //        {
        //            var form = new MultipartFormDataContent();
        //            var fileBytes = System.IO.File.ReadAllBytes(filePath);
        //            var fileContent = new ByteArrayContent(fileBytes);
        //            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/pdf");

        //            form.Add(fileContent, "file", filePath);
        //            string options = JsonConvert.SerializeObject(new
        //            {
        //                access = accessLevel,
        //                overwrite = false,
        //                duplicateValidationStrategy = "NONE"
        //            });
        //        form.Add(new StringContent(options), "options");
        //            form.Add(new StringContent("true"), "overwrite");
        //            form.Add(new StringContent("my-folder"), "folderPath");
        //        //form.Add(new StringContent(optionsJson, Encoding.UTF8, "application/json"), "options");
        //            // 3️⃣ Add Folder Path
        //            form.Add(new StringContent("/Contract"), "folderPath");

        //            var response = await client.PostAsync($"{_baseUrl}/files/v3/files", form);
        //            var result = await response.Content.ReadAsStringAsync();
        //            return result;
        //        }
        //    }
        public async Task<string> UploadContractFileAsync(IFormFile file, string accesstoken)
        {
            try
            {
                using (var client = GetClient(accesstoken))
                {
                    using var form = new MultipartFormDataContent();

                    //  Read file correctly
                    using var stream = file.OpenReadStream();
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();

                    var fileContent = new ByteArrayContent(fileBytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    //  Correct file name
                    form.Add(fileContent, "file", file.FileName);

                    //  HubSpot options
                    var options = new
                    {
                        access = "PRIVATE",
                        overwrite = false,
                        duplicateValidationStrategy = "NONE"
                    };

                    string optionsJson = JsonConvert.SerializeObject(options);

                    form.Add(new StringContent(optionsJson, Encoding.UTF8, "application/json"), "options");

                    // Optional folder
                     form.Add(new StringContent("/Contract"), "folderPath");

                    var response = await client.PostAsync("https://api.hubapi.com/files/v3/files", form);

                    var result = await response.Content.ReadAsStringAsync();

                    //  IMPORTANT: Check failure
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"HubSpot Upload Failed: {result}");
                    }
                    var jsonDoc = JsonDocument.Parse(result);
                    if (jsonDoc.RootElement.TryGetProperty("id", out var idElement))
                    {
                        var id = idElement.GetString();
                        return $"{id}";
                    }

                    //if (result.Contains("already exists"))
                    //{
                    //    return await GetContactByEmail(email);
                    //}
                    else
                    {
                        Console.WriteLine("Unexpected response: " + result);
                        throw new Exception("HubSpot did not return ID");
                    }
                   // return result;
                }
            }
            catch (Exception ex)
            {
                return "Exception: " + ex.Message;
            }
        }
        // 3. Associate file with Contact via Engagements (Note)
        public async Task<string> AssociateFileWithContactAsync(string contactId, string fileId, string accesstoken)
        {
            try
            {
                using (var client = GetClient(accesstoken))
                {
                    var payload = new
                    {
                        engagement = new
                        {
                            type = "NOTE",
                            active = "true",
                            // ownerId=123,
                            timestamp = 23564582
                        },
                        associations = new
                        {
                            contactIds = new[] { contactId },
                            //companyIds = new[] {},
                            //dealIds = new[] {  },
                            //ticketIds= new[] {  }
                        },
                        attachments = new[]
                        {
                        new { id = fileId }
                    },
                        metadata = new { body = $"Signed contract attached. File ID: {fileId}" }
                    };
                    var json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync($"{_baseUrl}/engagements/v1/engagements", content);
                    var result = await response.Content.ReadAsStringAsync();
                    

                    if (response.IsSuccessStatusCode)
                    {
                        return "✅ Resume successfully attached to contact.";
                    }
                    else
                    { 
                        var error = await response.Content.ReadAsStringAsync();
                        return $"❌ Failed to attach file: {error}";
                    }
                }
            }
            catch (Exception ex)
            {
                return "Exception: " + ex.Message;
            }
        }

        // 4. Get contact
        public async Task<string> GetContactsAsync(string accessToken)
        {
            using (var client = GetClient(accessToken))
            {
                var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/crm/v3/objects/contacts");
                var response = await client.SendAsync(request);
                return await response.Content.ReadAsStringAsync();
            }
            
        }
    }
}
