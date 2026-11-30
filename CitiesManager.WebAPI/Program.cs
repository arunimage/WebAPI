using Asp.Versioning;
using CitiesManager.Core.Identity;
using CitiesManager.Core.ServiceContracts;
using CitiesManager.Core.Services;
using CitiesManager.Infrastructure.DatabaseContext;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddControllers(options =>
{
  options.Filters.Add(new ProducesAttribute("application/json"));
  options.Filters.Add(new ConsumesAttribute("application/json"));

  //Authorization Policy
  var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
  options.Filters.Add(new AuthorizeFilter(policy));
})
  .AddXmlSerializerFormatters();


builder.Services.AddTransient<IJwtService, JwtService>();


builder.Services.AddApiVersioning(config =>
{
  config.DefaultApiVersion = new ApiVersion(1, 0);
  config.AssumeDefaultVersionWhenUnspecified = true;
  config.ReportApiVersions = true;

  config.ApiVersionReader = new UrlSegmentApiVersionReader();
  //Read version from request url at "apiVersion" constraint

  //config.ApiVersionReader = new QueryStringApiVersionReader();
  //Read version form request query string called "api-version"  eg: api-version=1.0

  //config.ApiVersionReader = new HeaderApiVersionReader("api-version");
  //Read version number from request header called "api-version". eg: api-version: 1.0
});

//swagger
builder.Services.AddEndpointsApiExplorer(); //Generates description for all endpoints
builder.Services.AddSwaggerGen(options =>
{
  options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "api.xml"));

  options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo() { Title = "Custom API Name", Version = "1.0" });

  options.SwaggerDoc("v2", new Microsoft.OpenApi.OpenApiInfo() { Title = "Custom API Name", Version = "2.0" });
});


builder.Services.AddApiVersioning()
  .AddApiExplorer(options =>
  {
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
  });


builder.Services.AddCors(options =>
{
  options.AddDefaultPolicy(policyBuilder =>
  {
    //policyBuilder.WithOrigins("http://localhost:4200");

    var allowedOrigins = builder.Configuration
            .GetSection("AllowedOrigins")
            .Get<string[]>();

    policyBuilder.WithOrigins(allowedOrigins);

    policyBuilder.WithHeaders("Authorization", "origin", "accept", "content-type")
    .WithMethods("GET", "POST", "PUT", "DELETE");
  });

  options.AddPolicy("4100Client", policyBuilder =>
  {
    var allowedOrigins = builder.Configuration
            .GetSection("AllowedOrigins2")
            .Get<string[]>();

    policyBuilder.WithOrigins(allowedOrigins);

    policyBuilder.WithHeaders("Authorization", "origin", "accept")
    .WithMethods("GET");
  });
});

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
  options.Password.RequiredLength = 5;
  options.Password.RequireNonAlphanumeric = false;
  options.Password.RequireUppercase = false;
  options.Password.RequireLowercase = true;
  options.Password.RequireDigit = true;
})
  .AddEntityFrameworkStores<ApplicationDbContext>()
  .AddDefaultTokenProviders()
  .AddUserStore<UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, Guid>>()
  .AddRoleStore<RoleStore<ApplicationRole, ApplicationDbContext, Guid>>();

//JWT
builder.Services.AddAuthentication(options =>
{
  options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
  options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
  .AddJwtBearer(options =>
  {
    options.TokenValidationParameters = new TokenValidationParameters()
    {
      ValidateAudience = true,
      ValidAudience = builder.Configuration["Jwt:Audience"],
      ValidateIssuer = true,
      ValidIssuer = builder.Configuration["Jwt:Issuer"],
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
  });
;


builder.Services.AddAuthentication(options =>
{

});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
  options.SwaggerEndpoint("/swagger/v1/swagger.json", "1.0");
  options.SwaggerEndpoint("/swagger/v2/swagger.json", "2.0");
});

app.UseRouting();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
