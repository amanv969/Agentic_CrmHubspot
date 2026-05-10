
using Agentic_CrmHubspot.Db_Context;
using System.Security.Claims;

namespace Agentic_CrmHubspot.service
{
    public class UserTokenService : IUserTokenService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContext;
        //private readonly HttpContextAccessor _httpContextAccessor;
        //private readonly IHttpContextAccessor _httpContextAccessor;
        public UserTokenService(AppDbContext dbContext, IHttpContextAccessor httpContext)
        {
            _db = dbContext;
            _httpContext = httpContext;
        }


        //public UserTokenService()
        //{
        //    _httpContext = httpContext;
        //}

        public string? GetCurrentUserId()
        {
            return _httpContext.HttpContext?
                .User
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                ?.Value;
        }

       
        //public async Task<string> GetHubSpotAccessTokenAsync()
        //{
        //    var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (string.IsNullOrEmpty(userId))
        //    {
        //        return null; // or throw an exception if user ID is required

        //    }
        //    var user = await _db.UserTokens.FindAsync(userId);
        //    return user?.AccessToken;
        //}
        //public string GetUserId()
        //{
        //    return _httpContextAccessor.HttpContext?.User?
        //        .FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //}
    }
}
