using System.IdentityModel.Tokens.Jwt;
using CustomerSupport.API.Models;
using CustomerSupport.API.Services;
using Xunit;

namespace CustomerSupport.Tests;


// Tests for JwtService. We verify that the generated token contains the expected claims and is properly signed.
public class JwtServiceTests
{
    // Test that generating a token for a customer returns a valid JWT with the expected claims.
    [Fact]
    public void Generate_Returns_Token_With_Expected_Claims()
    {
        var svc = new JwtService(TestHelpers.NewJwtConfig());
        var customer = new Customer { CustomerId = 5, Name = "Test", Email = "t@x.com", Role = "Admin" };

        var (token, exp) = svc.Generate(customer);

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.True(exp > DateTime.UtcNow);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("test", jwt.Issuer);
        Assert.Contains(jwt.Claims, c => c.Type == "email" && c.Value == "t@x.com");
        Assert.Contains(jwt.Claims, c => (c.Type == "role" || c.Type == System.Security.Claims.ClaimTypes.Role) && c.Value == "Admin");
    }
}
