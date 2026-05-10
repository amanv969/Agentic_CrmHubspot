using Agentic_CrmHubspot.API;
using Agentic_CrmHubspot.Db_Context;
using Agentic_CrmHubspot.model;
using Agentic_CrmHubspot.service;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using Org.BouncyCastle.Asn1.Ocsp;
//using Ubiety.Dns.Core;

namespace Agentic_CrmHubspot.Plugins
{
    public class HubSpotPlugin
    {
        private readonly HubspotHelper_service _hubspot;
        private readonly AppDbContext _context;
        private readonly UserTokenService _userTokenService;
        //private readonly ResumeParserService _resumeParserService;
        public HubSpotPlugin(HubspotHelper_service hubspot, AppDbContext appDbContext)
        {
            _hubspot = hubspot;
            _context = appDbContext;
            //_resumeParserService = resumeParserService;
            //_userTokenService = userTokenService;

        }
        //[KernelFunction("upload")]
        //public async Task<string> UploadFile(IFormFile file)
        //{
        //    return await _resumeParserService.ExtractTextFromResume(file);
        //}
        [KernelFunction("create_contact")]
        public async Task<string> CreateContact(string firstname, string email, string? lastname=null, string? mobilephone=null,string? company=null)
        {
            return await _hubspot.CreateContact(firstname, email, lastname,  mobilephone, company);
        }

        [KernelFunction("get_all_contact")]
        public async Task<string> GetallContact()
        {

            return await _hubspot.GetAllContacts();
        }
        [KernelFunction("Update_contact")]
        public async Task<string> UpdateContact(string email,string? phone = null, string? startdate = null, string? Enddate = null)
        {
            return await _hubspot.updatecustomdate(email, phone, startdate, Enddate);
        }


    }
}