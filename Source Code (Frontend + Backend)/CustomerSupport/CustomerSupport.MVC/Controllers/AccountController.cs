using System.Security.Claims;       // For handling user claims during authentication.
using Microsoft.AspNetCore.Authentication;  // For managing user authentication and sign-in/sign-out processes.
using Microsoft.AspNetCore.Authentication.Cookies; // For using cookie-based authentication, which is the method used to manage user sessions in this application.
using Microsoft.AspNetCore.Mvc; // Base class for MVC controllers and attributes for handling HTTP requests.

using CustomerSupport.MVC.Services; // Contains ApiClient for communicating with the backend API.
using CustomerSupport.MVC.Models;  

namespace CustomerSupport.MVC.Controllers;



// AccountController handles user authentication (login, registration, logout) to manages user sessions.
public class AccountController : Controller
{


    // Dependency injection of ApiClient to interact with the backend API for authentication, instead of directly accessing the database.
    private readonly ApiClient _api;
    public AccountController(ApiClient api) => _api = api;




    // GET actions to display the login and registration forms.
    [HttpGet] public IActionResult Login() => View();
    [HttpGet] public IActionResult Register() => View();




    // POST actions to handle form submissions for login and registration. They validate the input, call the API, and manage user sessions based on the response.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {

        // Validate the incoming model. If invalid, return the view with validation errors.
        if (!ModelState.IsValid) return View(vm);       // 
        var (ok, data, err) = await _api.LoginAsync(vm); 
        
        //If credentials are wrong or API call fails, add an error to the model state and return the view.
        if (!ok || data == null) { ModelState.AddModelError("", err ?? "Login failed"); return View(vm); }  
        await SignInAsync(data);
        return data.Role == "Admin" ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Tickets");
    }




    // Handles user registration. Validates the input, calls the API to create a new user, and signs in the user if registration is successful.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var (ok, data, err) = await _api.RegisterAsync(vm);
        if (!ok || data == null) { ModelState.AddModelError("", err ?? "Register failed"); return View(vm); }
        await SignInAsync(data);
        return RedirectToAction("Index", "Tickets");
    }



    // Logs out the user by signing them out of the authentication scheme and deleting the JWT cookie, then redirects to the home page.
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete("jwt");
        return RedirectToAction("Index", "Home");
    }



    // Helper method to sign in the user by creating a JWT cookie and setting up the authentication claims based on the data returned from the API after a successful login or registration.
    private async Task SignInAsync(AuthResult data)
    {
        Response.Cookies.Append("jwt", data.Token, new CookieOptions
        {
            HttpOnly = true,  // Prevents client-side scripts from accessing the cookie, enhancing security against XSS attacks.
            Expires = data.ExpiresAt,  // Sets the cookie to expire at the same time as the JWT token.
            SameSite = SameSiteMode.Lax // Helps prevent CSRF attacks.
        });

        // Creates user identity information.
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, data.Name),
            new(ClaimTypes.Email, data.Email),
            new(ClaimTypes.Role, data.Role),
        };


        // Signs in the user by creating a ClaimsPrincipal and setting it in the authentication context, allowing the application to recognize the user as authenticated for subsequent requests.
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { ExpiresUtc = data.ExpiresAt, IsPersistent = true });
    }
}
