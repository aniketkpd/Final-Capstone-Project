using Microsoft.AspNetCore.Mvc;

namespace CustomerSupport.MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => View();
}
