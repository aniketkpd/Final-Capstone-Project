using CustomerSupport.API.Controllers;
using CustomerSupport.API.Data;
using CustomerSupport.API.Dtos;
using CustomerSupport.API.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CustomerSupport.Tests;



// Tests for TicketsController. We use an in-memory database seeded with test data and verify that the controller methods return the expected results based on the user role and ticket ownership.
public class TicketsControllerTests
{
    private static AppDbContext SeedDb()
    {
        var db = TestHelpers.NewDb();
        db.Customers.AddRange(
            new Customer { CustomerId = 1, Name = "Cust1", Email = "c1@x.com", PasswordHash = "h", Role = "Customer" },
            new Customer { CustomerId = 2, Name = "Cust2", Email = "c2@x.com", PasswordHash = "h", Role = "Customer" },
            new Customer { CustomerId = 99, Name = "Admin", Email = "a@x.com", PasswordHash = "h", Role = "Admin" }
        );
        db.Tickets.AddRange(
            new Ticket { TicketId = 10, Title = "T1", Description = "d", Status = TicketStatus.Open, CustomerId = 1 },
            new Ticket { TicketId = 11, Title = "T2", Description = "d", Status = TicketStatus.Open, CustomerId = 2 }
        );
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Customer_GetAll_Returns_Only_Own_Tickets()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(1, "Customer");

        var result = await ctrl.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<TicketDto>>(ok.Value);
        Assert.Single(list);
        Assert.All(list, t => Assert.Equal(1, t.CustomerId));
    }

    [Fact]
    public async Task Admin_GetAll_Returns_All_Tickets()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(99, "Admin");

        var result = await ctrl.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<TicketDto>>(ok.Value);
        Assert.Equal(2, list.Count());
    }

    [Fact]
    public async Task Create_Adds_Ticket_For_Current_User_With_Open_Status()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(1, "Customer");

        var result = await ctrl.Create(new CreateTicketDto("New", "desc"));
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<TicketDto>(created.Value);

        Assert.Equal(1, dto.CustomerId);
        Assert.Equal("Open", dto.Status);
        Assert.Equal(3, db.Tickets.Count());
    }

    [Fact]
    public async Task Customer_Cannot_Access_Other_Users_Ticket()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(1, "Customer");

        var result = await ctrl.Get(11);
        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task Admin_Updates_Ticket_Status()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(99, "Admin");

        var result = await ctrl.UpdateStatus(10, new UpdateTicketStatusDto(TicketStatus.Closed));
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<TicketDto>(ok.Value);

        Assert.Equal("Closed", dto.Status);
        Assert.Equal(TicketStatus.Closed, db.Tickets.Find(10)!.Status);
        Assert.NotNull(db.Tickets.Find(10)!.UpdatedDate);
    }

    [Fact]
    public async Task UpdateStatus_Returns_NotFound_For_Missing_Ticket()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(99, "Admin");

        var result = await ctrl.UpdateStatus(999, new UpdateTicketStatusDto(TicketStatus.Closed));
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Admin_Deletes_Ticket()
    {
        var db = SeedDb();
        var ctrl = new TicketsController(db);
        ctrl.SetUser(99, "Admin");

        var result = await ctrl.Delete(10);
        Assert.IsType<NoContentResult>(result);
        Assert.Null(db.Tickets.Find(10));
    }
}
