using System.ComponentModel.DataAnnotations;
using CustomerSupport.API.Models;

namespace CustomerSupport.API.Dtos;


// Data Transfer Objects (DTOs) for ticket-related operations, such as creating and updating tickets.
public record CreateTicketDto([Required, MaxLength(150)] string Title, [Required, MaxLength(2000)] string Description);
public record UpdateTicketStatusDto([Required] TicketStatus Status);


// The TicketDto class is used to transfer ticket data between the API and clients, including related customer information.
public class TicketDto
{
    public int TicketId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";

    public static TicketDto From(Ticket t) => new()
    {
        TicketId = t.TicketId,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status.ToString(),
        CreatedDate = t.CreatedDate,
        UpdatedDate = t.UpdatedDate,
        CustomerId = t.CustomerId,
        CustomerName = t.Customer?.Name ?? "",
        CustomerEmail = t.Customer?.Email ?? ""
    };
}
