using Agentic_CrmHubspot.API;
using Agentic_CrmHubspot.Db_Context;
using Agentic_CrmHubspot.Db_Helper;
using Agentic_CrmHubspot.model;
using Agentic_CrmHubspot.service;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Agentic_CrmHubspot.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class HubSpotController : Controller
    {
        private readonly HubSpotService _hubSpotService;
        private readonly HubSpotHelper _hubSpotHelper;
        //private readonly GetUserFromJWT _getUserFromJWT; 
        private readonly AppDbContext _context; // Add your DbContext here
        private readonly service.AuthenticationService _authenticationService;
        private readonly IConfiguration _config;
        public HubSpotController(IConfiguration config, HubSpotService hubSpotService, HubSpotHelper hubSpotHelper, AppDbContext context,service.AuthenticationService authenticationService) 
        {
            _hubSpotService = hubSpotService;
            _hubSpotHelper = hubSpotHelper;
            //_getUserFromJWT = getUserFromJWT;
            _context = context;
            _authenticationService= authenticationService;
            _config = config;
        }
        
        [HttpGet("connect")]
        public IActionResult Index([FromQuery] string userId)
        {
            //var userId = Request.Headers["X-User"].ToString();
            var authurl = _hubSpotService.GetAuthorizationUrl(userId);
            return Redirect(authurl);

        }
   
        [HttpGet("callback")]
        
        public async Task<IActionResult> Callback([FromQuery] string code,[FromQuery]string state)
        {
            
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest("Authoriztion code is missing");
            }
            if (string.IsNullOrEmpty(state))
            {
                return BadRequest("state is missing");
            }
            var userId = state;
            var tokenResponse = await _hubSpotService.ExchangeCodeForTokenAsync(code,userId);
            
            var userToken = new Db_Helper.UserToken
            {
                UserId = userId,
                AccessToken = tokenResponse.access_token,
                RefreshToken = tokenResponse.refresh_token,
                ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.expires_in)
            };
            var existingToken = await _context.UserTokens.FirstOrDefaultAsync(t => t.UserId == userToken.UserId);
            if (existingToken != null)
            {
                existingToken.AccessToken = userToken.AccessToken;
                existingToken.RefreshToken = userToken.RefreshToken;
                existingToken.ExpiresAt = userToken.ExpiresAt;
                _context.UserTokens.Update(existingToken);
            }
            else
            {
                await _context.UserTokens.AddAsync(userToken);
            }
            await _context.SaveChangesAsync();
            //var redirectUrl = $"http://localhost:5042/index.html?access_token={tokenResponse.access_token}";
            var redirectUrl = $"https://agniai.runasp.net";
            //""$"http://localhost:5042/index.html";
            return Redirect(redirectUrl);
        }


        //for refresh token
        public async Task<UserToken> GetUserTokenAsync(string userId)
        {
            return await _context.UserTokens.FirstOrDefaultAsync(t => t.UserId == userId);
        }

        public async Task<string> GetvalidUserTokenAsync(string userid)
        {
            var userToken = await GetUserTokenAsync(userid);
            if(userToken == null)
            {
                throw new Exception("User token not found");
            }
            if(userToken.ExpiresAt<= DateTime.UtcNow)
            {
                var newTokenResponse = await _hubSpotService.RefreshTokenAsync(userToken.RefreshToken);
                userToken.AccessToken = newTokenResponse.access_token;
                userToken.RefreshToken = newTokenResponse.refresh_token;
                userToken.ExpiresAt=DateTime.UtcNow.AddSeconds(newTokenResponse.expires_in);
                await _context.SaveChangesAsync();
            }
            return userToken.AccessToken;
        }

       
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var user = await _authenticationService.validUser(login);
            
            if (user == null)
            {
                return Unauthorized("Invalid email and password.");
            }
            // 🔥 Create Claims (IMPORTANT)
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // userId
        new Claim(ClaimTypes.Name, user.username ?? "")
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new 
            {
                Message = "Login successful",
                UserId = user.Id,
                Email = user.username,
                token=jwt
            });
        }

        //[HttpPost("contacts")]
        //public async Task<IActionResult> Getcontact([FromBody] ContactRequest request)
        //{
         
        //    var userToken = await _context.UserTokens
        //.FirstOrDefaultAsync(x => x.UserId == request.UserId);

        //    if (userToken == null)
        //        return BadRequest("HubSpot not connected");
            
        //    var contacts = await _hubSpotHelper.GetContactsAsync(userToken.AccessToken);
        //    return Ok(contacts);
                
            
        //}


        
    }
}
