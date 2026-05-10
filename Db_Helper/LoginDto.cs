namespace Agentic_CrmHubspot.Db_Helper
{
    public class LoginDto
    {
        public int Id { get; set; } 
        public required string username { get; set; }
        public required string Password { get; set; } 
    }
}
