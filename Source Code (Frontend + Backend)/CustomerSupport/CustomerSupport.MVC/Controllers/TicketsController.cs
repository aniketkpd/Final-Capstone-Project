using Microsoft.AspNetCore.Authorization;  // [Authorize] attribute ensures only authenticated users can access this controller
using Microsoft.AspNetCore.Mvc;  // Base class for MVC controllers, provides methods for returning views and JSON responses

using CustomerSupport.MVC.Services;
using CustomerSupport.MVC.Models;

namespace CustomerSupport.MVC.Controllers;



// This controller handles all ticket-related actions, such as listing tickets, creating new tickets, and viewing ticket details.
[Authorize]
public class TicketsController : Controller
{

    // Dependency injection of ApiClient to interact with the backend API for authentication, instead of directly accessing the database.
    
    private readonly ApiClient _api;
    public TicketsController(ApiClient api) => _api = api;




    // When a user visits the index page, it fetches all tickets from the API and displays them in the view.
    public async Task<IActionResult> Index() => View(await _api.GetTicketsAsync());

    // Displays the form to create a new ticket.
    [HttpGet] public IActionResult Create() => View();



    // Handles the form submission to create a new ticket. It validates the input, calls the API to create the ticket, and redirects back to the index page if successful. If there are validation errors or if the API call fails, it redisplays the form with error messages.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTicketViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var ok = await _api.CreateTicketAsync(vm);
        if (!ok) { ModelState.AddModelError("", "Failed to create ticket."); return View(vm); }
        return RedirectToAction(nameof(Index));
    }

    // Displays the details of a specific ticket. It fetches the ticket from the API using the provided ID and displays it in the view. If the ticket is not found, it returns a 404 Not Found response.
    public async Task<IActionResult> Details(int id)
    {
        var t = await _api.GetTicketAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    // ===== AJAX endpoints (return JSON) =====\

    // Provides a JSON endpoint to fetch the list of tickets, which can be used for dynamic updates on the admin dashboard without a full page reload.
    [HttpGet]
    public async Task<IActionResult> ListJson()
    {
        var tickets = await _api.GetTicketsAsync();
        return Json(tickets);
    }
}
