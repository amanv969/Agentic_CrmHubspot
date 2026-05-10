using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Agentic_CrmHubspot.Db_Context
{
    public class GetUserFromJWT
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public GetUserFromJWT(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string GetUserIdFromJWT(Db_Helper.LoginDto login)
        {
            var user = _contextAccessor.HttpContext?.User;
            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
