using System.Text;
using ApiCommerce.Repository.IRepository;
using ApiEcommerce.Repository;
using Asp.Versioning;
using dv_apicommerce.Constants;
using dv_apicommerce.Data;
using dv_apicommerce.Mapping;
using dv_apicommerce.Mapping.Products;
using dv_apicommerce.Models;
using dv_apicommerce.Repository;
using dv_apicommerce.Repository.IRepository;
// Mapster
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Connection
var conn = builder.Configuration.GetConnectionString("ConexionSql");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(conn)
  .UseSeeding((context, _) =>
  {
      var appContext = (ApplicationDbContext)context;
      DataSeeder.SeedData(appContext);
      appContext.SaveChanges();
  })
);

// Cache
builder.Services.AddResponseCaching(options =>
{
    options.MaximumBodySize = 1024 * 1024;
    options.UseCaseSensitivePaths = true;
});

// Repositories
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

var typeAdapterConfig = new TypeAdapterConfig();
typeAdapterConfig.RegisterUserMappings();
typeAdapterConfig.RegisterProductMappings();
typeAdapterConfig.RegisterCategoryMappings();
builder.Services.AddSingleton(typeAdapterConfig);
builder.Services.AddScoped<IMapper, ServiceMapper>();

// ! Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var warn = "Secret key isn't configured";
var secretKey = builder.Configuration.GetValue<string>("ApiSettings:SecretKey") ?? throw new InvalidOperationException(warn);

// ! JWT Authentication
builder.Services.AddAuthentication(op =>
{
    op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(
    op =>
    {
        op.RequireHttpsMetadata = false;
        op.SaveToken = true;
        op.TokenValidationParameters = new()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    }
);

// Add services to the container.
builder.Services.AddControllers(
    op =>
    {
        op.CacheProfiles.Add(CacheProfiles.Default10, CacheProfiles.Profile10);
        op.CacheProfiles.Add(CacheProfiles.Default20, CacheProfiles.Profile20);
    }
);


// ? Versioning
var apiVersioningBuilder = builder.Services.AddApiVersioning(
    op =>
    {
        op.AssumeDefaultVersionWhenUnspecified = true;
        op.DefaultApiVersion = new ApiVersion(1, 0);
        op.ReportApiVersions = true;
    }
);

apiVersioningBuilder.AddApiExplorer(
    op =>
    {
        op.GroupNameFormat = "'v'VVV";
        op.SubstituteApiVersionInUrl = true;
    }
);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
options =>
  {
      options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
      {
          Description = "Nuestra API utiliza la Autenticación JWT usando el esquema Bearer. \n\r\n\r" +
                      "Ingresa la palabra a continuación el token generado en login.\n\r\n\r" +
                      "Ejemplo: \"12345abcdef\"",
          Name = "Authorization",
          In = ParameterLocation.Header,
          Type = SecuritySchemeType.Http,
          Scheme = "Bearer"
      });
      options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
      {
        new OpenApiSecurityScheme
        {
          Reference = new OpenApiReference
          {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
          },
          Scheme = "oauth2",
          Name = "Bearer",
          In = ParameterLocation.Header
        },
        new List<string>()
      }
    });
      options.SwaggerDoc("v1", new OpenApiInfo
      {
          Version = "v1",
          Title = "API Commerce",
          Description = "API para gestionar productos y categorias",
          TermsOfService = new Uri("https://example.com/terms"),
          Contact = new OpenApiContact
          {
              Name = "Licencia de contacto",
              Url = new Uri("https://example.com/contact")
          },
          License = new OpenApiLicense
          {
              Name = " Licencia de uso",
              Url = new Uri("https://example.com/license")
          }
      });

      options.SwaggerDoc("v2", new OpenApiInfo
      {
          Version = "v2",
          Title = "API Commerce v2",
          Description = "API para gestionar productos y categorias",
          TermsOfService = new Uri("https://example.com/terms"),
          Contact = new OpenApiContact
          {
              Name = "Licencia de contacto",
              Url = new Uri("https://example.com/contact")
          },
          License = new OpenApiLicense
          {
              Name = " Licencia de uso",
              Url = new Uri("https://example.com/license")
          }
      });
  }
);

// ? CORS
var policies = PolicyNames.AllowSpecificOrigin;
builder.Services.AddCors(op => op.AddPolicy(policies, builder => builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(op => op.SwaggerEndpoint("/swagger/v1/swagger.json", "v1"));
    app.UseSwaggerUI(op => op.SwaggerEndpoint("/swagger/v2/swagger.json", "v2"));
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors(policies);

app.UseResponseCaching();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
