using CustomerSupport.API.Controllers;
using CustomerSupport.API.Dtos;
using CustomerSupport.API.Models;
using CustomerSupport.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CustomerSupport.Tests;


// Tests for AuthController. We mock the JWT service and use an in-memory database for testing.
public class AuthControllerTests
{
    private static AuthController NewController(out Mock<IJwtService> jwtMock, out CustomerSupport.API.Data.AppDbContext db)
    {
        db = TestHelpers.NewDb();
        jwtMock = new Mock<IJwtService>();
        jwtMock.Setup(j => j.Generate(It.IsAny<Customer>()))
            .Returns(("fake-token", DateTime.UtcNow.AddHours(1)));
        return new AuthController(db, jwtMock.Object);
    }

    [Fact]
    public async Task Register_Creates_Customer_And_Returns_Token()
    {
        var ctrl = NewController(out var jwt, out var db);

        var result = await ctrl.Register(new RegisterDto("Alice", "a@x.com", "secret1"));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var body = Assert.IsType<AuthResponseDto>(ok.Value);
        Assert.Equal("fake-token", body.Token);
        Assert.Equal("Customer", body.Role);
        Assert.Single(db.Customers);
    }

    [Fact]
    public async Task Register_Duplicate_Email_Returns_Conflict()
    {
        var ctrl = NewController(out _, out var db);
        db.Customers.Add(new Customer { Name = "X", Email = "dup@x.com", PasswordHash = "h", Role = "Customer" });
        await db.SaveChangesAsync();

        var result = await ctrl.Register(new RegisterDto("X", "dup@x.com", "secret1"));

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_With_Valid_Credentials_Returns_Token()
    {
        var ctrl = NewController(out _, out var db);
        db.Customers.Add(new Customer
        {
            Name = "Bob",
            Email = "b@x.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password1"),
            Role = "Customer"
        });
        await db.SaveChangesAsync();

        var result = await ctrl.Login(new LoginDto("b@x.com", "password1"));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var body = Assert.IsType<AuthResponseDto>(ok.Value);
        Assert.Equal("fake-token", body.Token);
    }

    [Fact]
    public async Task Login_With_Invalid_Password_Returns_Unauthorized()
    {
        var ctrl = NewController(out _, out var db);
        db.Customers.Add(new Customer
        {
            Name = "Bob",
            Email = "b@x.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password1"),
            Role = "Customer"
        });
        await db.SaveChangesAsync();

        var result = await ctrl.Login(new LoginDto("b@x.com", "wrong"));

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_Unknown_Email_Returns_Unauthorized()
    {
        var ctrl = NewController(out _, out _);
        var result = await ctrl.Login(new LoginDto("none@x.com", "whatever"));
        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }
}
