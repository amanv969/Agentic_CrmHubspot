using Agentic_CrmHubspot.model;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Agentic_CrmHubspot.Db_Helper;
using Microsoft.AspNetCore.Mvc;
namespace Agentic_CrmHubspot.service
{
    public class HubSpotService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public HubSpotService(IConfiguration config, HttpClient httpClient)
        {
            _config = config;
            _httpClient = httpClient;
        }

        public string GetAuthorizationUrl(string userid)
        {
           
            var clientId = _config["HubSpot:ClientId"];
            var redirectUri = Uri.EscapeDataString(_config["HubSpot:RedirectUri"]);
            var scopes = Uri.EscapeDataString(_config["HubSpot:Scopes"]);

            return $"https://app.hubspot.com/oauth/authorize?client_id={clientId}&redirect_uri={redirectUri}&scope={scopes}&state={userid}";
        }

        public async Task<HubSpotTokenResponse> ExchangeCodeForTokenAsync(string code, string state)
        {
            var values = new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "client_id", _config["HubSpot:ClientId"] },
                { "client_secret", _config["HubSpot:ClientSecret"] },
                { "redirect_uri", _config["HubSpot:RedirectUri"] },
                { "code", code },
                { "state", state }
            };

            var content = new FormUrlEncodedContent(values);

            var response = await _httpClient.PostAsync("https://api.hubapi.com/oauth/v1/token", content);
            var json = await response.Content.ReadAsStringAsync();

            var tokenResponse = JsonConvert.DeserializeObject<HubSpotTokenResponse>(json);
            if (tokenResponse == null)
            {
                throw new InvalidOperationException("Failed to deserialize HubSpotTokenResponse.");
            }
            return tokenResponse;
        }

        public async Task<HubSpotTokenResponse> RefreshTokenAsync(string refreshToken)
        {
            var values = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "client_id", _config["HubSpot:ClientId"] },
                { "client_secret", _config["HubSpot:ClientSecret"] },
                { "refresh_token", refreshToken }
            };

            var content = new FormUrlEncodedContent(values);

            var response = await _httpClient.PostAsync("https://api.hubapi.com/oauth/v1/token", content);
            var json = await response.Content.ReadAsStringAsync();

            var tokenResponse = JsonConvert.DeserializeObject<HubSpotTokenResponse>(json);
            if (tokenResponse == null)
            {
                throw new InvalidOperationException("Failed to deserialize HubSpotTokenResponse.");
            }
            return tokenResponse;
        }

        


    }
}
