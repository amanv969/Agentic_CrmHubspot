using Agentic_CrmHubspot.Db_Helper;
using Microsoft.Azure.Documents;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Agentic_CrmHubspot.Jwt
{
    public class GetUserFromJWTToken
    {
        private readonly IConfiguration _config;

        public GetUserFromJWTToken(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> GetUserFromJWT(Db_Helper.LoginDto login)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, login.Id.ToString()),
                // Use Id as email claim if no username property exists
                new Claim(ClaimTypes.Email, login.username ?? string.Empty)
            };

            var jwtKey = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new InvalidOperationException("JWT key is not configured.");
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
