using Agentic_CrmHubspot.Db_Context;
using Agentic_CrmHubspot.Db_Helper;
using Microsoft.EntityFrameworkCore;

namespace Agentic_CrmHubspot.service
{
    
    public class AuthenticationService
    {
        private readonly AppDbContext _context;
        public AuthenticationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Db_Helper.User?>validUser(LoginDto dto)
        {
            var user = await _context.User.FirstOrDefaultAsync(u => u.username == dto.username && u.Password == dto.Password);
            if(user==null)
            {
                return null;
            }
            if(user.Password!=dto.Password)
            {
                return null;
            }
            return user;
        }
    }
}
