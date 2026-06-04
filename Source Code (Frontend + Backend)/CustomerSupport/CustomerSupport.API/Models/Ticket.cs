using System.ComponentModel.DataAnnotations;

namespace CustomerSupport.API.Models;

public enum TicketStatus { Open = 0, InProgress = 1, Closed = 2 }

public class Ticket
{
    public int TicketId { get; set; }
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
}
