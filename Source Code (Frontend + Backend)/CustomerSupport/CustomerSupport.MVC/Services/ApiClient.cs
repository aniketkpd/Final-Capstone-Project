using System.Net.Http.Headers; // Used for: Authorization: Bearer jwt_token
using System.Net.Http.Json;     // Provides helper methods: PostAsJsonAsync, ReadFromJsonAsync, etc.
 
using CustomerSupport.MVC.Models;

namespace CustomerSupport.MVC.Services; 

public class ApiClient
{

    // Used for making HTTP requests.
    private readonly HttpClient _http;  

    // IHttpContextAccessor allows us to access the current HTTP context, which is needed to read the JWT token from cookies.
    private readonly IHttpContextAccessor _ctx;


    // The constructor takes the HttpClient and IHttpContextAccessor as parameters and assigns them to private fields for later use in API calls.
    public ApiClient(HttpClient http, IHttpContextAccessor ctx)
    { 
        _http = http;
         _ctx = ctx;
    }


    // AttachToken is a helper method that reads the JWT token from the "jwt" cookie and sets the Authorization header for subsequent API requests. 
    private void AttachToken()
    {
        var token = _ctx.HttpContext?.Request.Cookies["jwt"];
        _http.DefaultRequestHeaders.Authorization =
            !string.IsNullOrEmpty(token) ? new AuthenticationHeaderValue("Bearer", token) : null;
    }


    // The following methods are the main API calls for authentication and ticket management. 
    
    // Each method makes an HTTP request to the corresponding API endpoint, handles the response, and returns a tuple indicating success, any data returned, and error messages if applicable.

    public async Task<(bool ok, AuthResult? data, string? error)> LoginAsync(LoginViewModel vm)
    {
        var res = await _http.PostAsJsonAsync("/api/auth/login", new { vm.Email, vm.Password });
        if (!res.IsSuccessStatusCode) return (false, null, "Invalid credentials.");
        return (true, await res.Content.ReadFromJsonAsync<AuthResult>(), null);
    }

    public async Task<(bool ok, AuthResult? data, string? error)> RegisterAsync(RegisterViewModel vm)
    {
        var res = await _http.PostAsJsonAsync("/api/auth/register", new { vm.Name, vm.Email, vm.Password });
        if (!res.IsSuccessStatusCode)
        {
            var msg = await res.Content.ReadAsStringAsync();
            return (false, null, $"Registration failed: {msg}");
        }
        return (true, await res.Content.ReadFromJsonAsync<AuthResult>(), null);
    }

    public async Task<List<TicketViewModel>> GetTicketsAsync()
    {
        AttachToken();
        var res = await _http.GetAsync("/api/tickets");
        if (!res.IsSuccessStatusCode) return new();
        return await res.Content.ReadFromJsonAsync<List<TicketViewModel>>() ?? new();
    }

    public async Task<TicketViewModel?> GetTicketAsync(int id)
    {
        AttachToken();
        var res = await _http.GetAsync($"/api/tickets/{id}");
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<TicketViewModel>();
    }

    public async Task<bool> CreateTicketAsync(CreateTicketViewModel vm)
    {
        AttachToken();
        var res = await _http.PostAsJsonAsync("/api/tickets", new { vm.Title, vm.Description });
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        AttachToken();
        // Status enum: Open=0, InProgress=1, Closed=2
        var statusValue = status switch { "Open" => 0, "InProgress" => 1, "Closed" => 2, _ => 0 };
        var res = await _http.PutAsJsonAsync($"/api/tickets/{id}/status", new { Status = statusValue });
        return res.IsSuccessStatusCode;
    }
}
