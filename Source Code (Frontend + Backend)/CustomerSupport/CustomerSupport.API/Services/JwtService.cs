// This code implements a JWT (JSON Web Token) generation service. 
// Its purpose is to create a signed authentication token for a customer after they log in.

using System.IdentityModel.Tokens.Jwt; // used to create and handle JWT tokens
using System.Security.Claims; // used to store user information in the token
using System.Text;          
using Microsoft.IdentityModel.Tokens;

using CustomerSupport.API.Models;

namespace CustomerSupport.API.Services;


// The IJwtService interface defines a contract for generating JWT tokens.
public interface IJwtService
{
    (string token, DateTime expiresAt) Generate(Customer customer);
}



// The JwtService class implements the IJwtService interface and provides the logic to generate a JWT token for a given customer.
public class JwtService : IJwtService
{

    // The constructor takes an IConfiguration object to access the appsettings.json, such as the secret key and token expiration time.
    private readonly IConfiguration _cfg;
    public JwtService(IConfiguration cfg) => _cfg = cfg;



    // The Generate method creates a JWT token for the provided customer. 
    // It includes claims such as the customer's ID, email, name, and role.
    public (string token, DateTime expiresAt) Generate(Customer c)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(int.Parse(_cfg["Jwt:ExpiresMinutes"] ?? "120"));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, c.CustomerId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, c.Email),
            new Claim("name", c.Name),
            new Claim(ClaimTypes.NameIdentifier, c.CustomerId.ToString()),
            new Claim(ClaimTypes.Role, c.Role),
        };

        var token = new JwtSecurityToken(
            issuer: _cfg["Jwt:Issuer"],
            audience: _cfg["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
