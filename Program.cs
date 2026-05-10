using Agentic_CrmHubspot.API;
using Agentic_CrmHubspot.Db_Context;
using Agentic_CrmHubspot.model;
using Agentic_CrmHubspot.service;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Agentic_CrmHubspot.Plugins;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(Options=>Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserTokenService,UserTokenService>();

builder.Services.AddScoped<HubSpotHelper>();
builder.Services.AddScoped<HubSpotService>();
builder.Services.AddScoped<HubspotHelper_service>();
//builder.Services.AddScoped<KernelService>();
builder.Services.AddScoped<AuthenticationService>();
builder.Services.AddControllers();
builder.Services.AddHttpClient<HubSpotHelper>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<KernelService>();
builder.Services.AddScoped<HubSpotPlugin>();
builder.Services.AddScoped<ResumeParserService>();
builder.Services.AddScoped<ResumeUploadPlugin>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5042", "https://agniai.runasp.net")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

///Using JWTToken here 
///var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
//builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"];
        if (string.IsNullOrEmpty(jwtKey))
        {
            throw new InvalidOperationException("JWT key is not configured. Please set 'Jwt:Key' in your configuration.");
        }
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();
app.UseCors("AllowFrontend");
app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
//app.UseSession();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
