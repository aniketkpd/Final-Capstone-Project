using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using CustomerSupport.API.Data;
using CustomerSupport.API.Models;
using CustomerSupport.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Registers the JwtService as a scoped service, allowing it to be injected into controllers and other services where needed.
builder.Services.AddScoped<IJwtService, JwtService>();


// Configures JWT authentication, specifying how tokens should be validated, including issuer, audience, lifetime, and signing key.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// Adds authorization services to the application, enabling role-based access control and policy-based authorization in controllers and actions.
builder.Services.AddAuthorization();


// Configures CORS to allow requests from specified origins, enabling the frontend application to communicate with the API without cross-origin issues.
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5081", "https://localhost:7081")
     .AllowAnyHeader().AllowAnyMethod()));


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


// Configures Swagger for API documentation, including security definitions for JWT authentication, allowing developers to test API endpoints directly from the Swagger UI with proper authentication.
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Customer Support API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Example: \"Bearer {token}\"",
        Name = "Authorization", In = ParameterLocation.Header, Type = SecuritySchemeType.ApiKey, Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
});



var app = builder.Build();

// Migrate + seed admin
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Create the database if it doesn't exist.
    db.Database.EnsureCreated();

    var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var email = cfg["SeedAdmin:Email"]!;
    if (!db.Customers.Any(c => c.Email == email))
    {
        db.Customers.Add(new Customer
        {
            Name = cfg["SeedAdmin:Name"]!,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(cfg["SeedAdmin:Password"]!),
            Role = "Admin"
        });
        db.SaveChanges();
    }
}



// middleware pipeline configuration, enabling Swagger for API documentation, CORS for cross-origin requests.
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
