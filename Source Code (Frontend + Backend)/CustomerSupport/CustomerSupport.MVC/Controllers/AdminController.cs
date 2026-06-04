using Microsoft.AspNetCore.Authorization;  // Used for role-based access control.
using Microsoft.AspNetCore.Mvc;         // Base class for MVC controllers and attributes for handling HTTP requests.
using CustomerSupport.MVC.Services; // Contains ApiClient for communicating with the backend API.




namespace CustomerSupport.MVC.Controllers;

// This controller is accessible only to users with the Admin role.
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{

    // Dependency injection of ApiClient to interact with the backend API for authentication, instead of directly accessing the database.
    private readonly ApiClient _api;
    public AdminController(ApiClient api) => _api = api;



    // when an admin visits the index page, it fetches all tickets from the API and displays them in the view.
    public async Task<IActionResult> Index() => View(await _api.GetTicketsAsync());


    // Handles the form submission to update the status of a ticket. It calls the API to update the status and then redirects back to the index page to show the updated list of tickets.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        await _api.UpdateStatusAsync(id, status);
        return RedirectToAction(nameof(Index));
    }




    // ===== AJAX endpoints (return JSON) =====

    // Provides a JSON endpoint to fetch the list of tickets, which can be used for dynamic updates on the admin dashboard without a full page reload.
    [HttpGet]
    public async Task<IActionResult> ListJson()
    {
        var tickets = await _api.GetTicketsAsync();
        return Json(tickets);
    }

    // Handles AJAX requests to update the status of a ticket. It calls the API to update the status and returns a JSON response indicating success or failure, along with the ticket ID and new status.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatusAjax(int id, string status)
    {
        var ok = await _api.UpdateStatusAsync(id, status);
        return Json(new { success = ok, id, status });
    }
}
