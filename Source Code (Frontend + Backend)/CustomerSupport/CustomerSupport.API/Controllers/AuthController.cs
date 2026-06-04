using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using CustomerSupport.API.Data;
using CustomerSupport.API.Dtos;
using CustomerSupport.API.Models;
using CustomerSupport.API.Services;

namespace CustomerSupport.API.Controllers;


// Handles user registration and login, issuing JWTs for authenticated sessions.

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{


    // Database context for accessing customer data.
    private readonly AppDbContext _db;

    // Used to generate tokens.
    private readonly IJwtService _jwt;

    // Constructor with dependency injection for database context and JWT service.
    public AuthController(AppDbContext db, IJwtService jwt) 
    { 
        _db = db; 
        _jwt = jwt;
    }






    // Registers a new user, ensuring the email is unique, and returns a JWT on success.
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await _db.Customers.AnyAsync(c => c.Email == dto.Email))
            return Conflict(new { message = "Email already registered." });

        var customer = new Customer
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Customer"
        };
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        var (token, exp) = _jwt.Generate(customer);
        return Ok(new AuthResponseDto(token, customer.Name, customer.Email, customer.Role, exp));
    }





    // Authenticates a user and returns a JWT on successful login.
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var c = await _db.Customers.FirstOrDefaultAsync(x => x.Email == dto.Email);
        if (c == null || !BCrypt.Net.BCrypt.Verify(dto.Password, c.PasswordHash))
            return Unauthorized(new { message = "Invalid credentials." });

        var (token, exp) = _jwt.Generate(c);
        return Ok(new AuthResponseDto(token, c.Name, c.Email, c.Role, exp));
    }
}
