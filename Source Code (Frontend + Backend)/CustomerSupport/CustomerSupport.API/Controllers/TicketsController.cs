using System.Security.Claims;
using CustomerSupport.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using CustomerSupport.API.Data;
using CustomerSupport.API.Dtos;

namespace CustomerSupport.API.Controllers;



// Handles ticket CRUD operations, with role-based access control for customers and admins.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{

    // Database context for accessing ticket and customer data.
    private readonly AppDbContext _db;

    // Constructor with dependency injection for database context.
    public TicketsController(AppDbContext db) => _db = db;

    // Helper properties to get current user's ID and role from JWT claims.
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? "Customer";

    // GET /api/tickets - Retrieves all tickets, with admins seeing all and customers seeing only their own.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketDto>>> GetAll()
    {
        IQueryable<Ticket> q = _db.Tickets.Include(t => t.Customer);
        if (CurrentRole != "Admin")
            q = q.Where(t => t.CustomerId == CurrentUserId);

        var list = await q.OrderByDescending(t => t.CreatedDate).ToListAsync();
        return Ok(list.Select(TicketDto.From));
    }


    // GET /api/tickets/{id} - Retrieves a specific ticket by ID, with access control based on role and ownership.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> Get(int id)
    {
        var t = await _db.Tickets.Include(x => x.Customer).FirstOrDefaultAsync(x => x.TicketId == id);
        if (t == null) return NotFound();
        if (CurrentRole != "Admin" && t.CustomerId != CurrentUserId) return Forbid();
        return Ok(TicketDto.From(t));
    }


    // POST /api/tickets - Creates a new ticket, associating it with the current user as the customer.
    [HttpPost]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<ActionResult<TicketDto>> Create(CreateTicketDto dto)
    {
        var t = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = TicketStatus.Open,
            CreatedDate = DateTime.UtcNow,
            CustomerId = CurrentUserId
        };
        _db.Tickets.Add(t);
        await _db.SaveChangesAsync();
        await _db.Entry(t).Reference(x => x.Customer).LoadAsync();
        return CreatedAtAction(nameof(Get), new { id = t.TicketId }, TicketDto.From(t));
    }


    // PUT /api/tickets/{id}/status - Updates the status of a ticket, restricted to admin users.
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TicketDto>> UpdateStatus(int id, UpdateTicketStatusDto dto)
    {
        var t = await _db.Tickets.Include(x => x.Customer).FirstOrDefaultAsync(x => x.TicketId == id);
        if (t == null) return NotFound();
        t.Status = dto.Status;
        t.UpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(TicketDto.From(t));
    }


    // DELETE /api/tickets/{id} - Deletes a ticket, restricted to admin users.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.Tickets.FindAsync(id);
        if (t == null) return NotFound();
        _db.Tickets.Remove(t);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
