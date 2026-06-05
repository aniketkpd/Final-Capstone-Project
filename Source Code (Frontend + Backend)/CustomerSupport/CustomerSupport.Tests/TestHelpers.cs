using System.Security.Claims;
using CustomerSupport.API.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CustomerSupport.Tests;


// Helper methods for tests. We create a new in-memory database for each test and provide a method to set the user context on controllers.
internal static class TestHelpers
{
    // Create a new in-memory database context for testing.
    public static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }


    // Create a new JWT configuration for testing.
    public static IConfiguration NewJwtConfig() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "this_is_a_super_secret_test_key_at_least_32_chars",
            ["Jwt:Issuer"] = "test",
            ["Jwt:Audience"] = "test",
            ["Jwt:ExpiresMinutes"] = "60"
        }).Build();


    // Set the user context on a controller for testing. This allows us to simulate authenticated requests with specific user IDs and roles.
    public static void SetUser(this ControllerBase ctrl, int userId, string role)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        }, "Test");
        ctrl.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }
}
