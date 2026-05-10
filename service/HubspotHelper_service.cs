using Agentic_CrmHubspot.API;
using Agentic_CrmHubspot.Db_Context;
using Agentic_CrmHubspot.Db_Helper;
using Microsoft.EntityFrameworkCore;

namespace Agentic_CrmHubspot.service
{
    public class HubspotHelper_service
    {
        private readonly IUserTokenService _userTokenService;
        private readonly AppDbContext _db;
        private readonly HubSpotHelper _helper;

        public HubspotHelper_service(IUserTokenService userTokenService, AppDbContext db, HubSpotHelper helper)
        {
            _userTokenService = userTokenService;
            _db = db;
            _helper = helper;
        }

        public async Task<string> GetAllContacts()
        {
            var userId = _userTokenService.GetCurrentUserId();

            if (string.IsNullOrEmpty(userId.ToString()))
                return "User not authenticated";

            //var user = await _db.UserTokens.FindAsync(int.Parse(userId.ToString()));
            var user = await _db.UserTokens.FirstOrDefaultAsync(x => x.UserId.ToString() == userId.ToString());
            if (user == null)
                return "User not found";

            if (string.IsNullOrEmpty(user.AccessToken))
                return "HubSpot not connected";

            return await _helper.GetContactsAsync(user.AccessToken);
        }
        public async Task<string> CreateContact(string firstname, string email, string? lastname=null,  string? mobilephone=null, string? company = null)
        {
            var userId = _userTokenService.GetCurrentUserId();
            if (string.IsNullOrEmpty(userId.ToString()))
                return "User not Authenticated";
            var user = await _db.UserTokens.FirstOrDefaultAsync(x => x.UserId.ToString() == userId.ToString());
            if (user == null)
                return "User not Fount";
            if (string.IsNullOrEmpty(user.AccessToken))
                return "Hubspot not connected";
            return await _helper.createContactAsync(firstname, email, lastname,  mobilephone, company, user.AccessToken);
        }

        public async Task<string> updatecustomdate(string email, string? phone = null, string? startdate = null, string? Enddate = null)
        {
            var userId = _userTokenService.GetCurrentUserId();

            if (string.IsNullOrEmpty(userId.ToString()))
                return "User not authenticated";

            //var user = await _db.UserTokens.FindAsync(int.Parse(userId.ToString()));
            var user = await _db.UserTokens.FirstOrDefaultAsync(x => x.UserId.ToString() == userId.ToString());
            if (user == null)
                return "User not found";

            if (string.IsNullOrEmpty(user.AccessToken))
                return "HubSpot not connected";
            return await _helper.UpdateCustomeDatesAsync(email, phone, startdate, Enddate, user.AccessToken);
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var userId = _userTokenService.GetCurrentUserId();

            if (string.IsNullOrEmpty(userId.ToString()))
                return "User not authenticated";

            //var user = await _db.UserTokens.FindAsync(int.Parse(userId.ToString()));
            var user = await _db.UserTokens.FirstOrDefaultAsync(x => x.UserId.ToString() == userId.ToString());
            if (user == null)
                return "User not found";

            if (string.IsNullOrEmpty(user.AccessToken))
                return "HubSpot not connected";

            return await _helper.UploadContractFileAsync(file, user.AccessToken);

        }
        public async Task<string> Associatefilecontact(string fileId,string contactId)
        {
            var userId = _userTokenService.GetCurrentUserId();

            if (string.IsNullOrEmpty(userId.ToString()))
                return "User not authenticated";

            //var user = await _db.UserTokens.FindAsync(int.Parse(userId.ToString()));
            var user = await _db.UserTokens.FirstOrDefaultAsync(x => x.UserId.ToString() == userId.ToString());
            if (user == null)
                return "User not found";

            if (string.IsNullOrEmpty(user.AccessToken))
                return "HubSpot not connected";
            return await _helper.AssociateFileWithContactAsync(contactId, fileId, user.AccessToken);
        }


    }
}
