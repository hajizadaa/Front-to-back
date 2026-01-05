using Microsoft.AspNetCore.Mvc;

namespace Front_to_back.Controllers;

public class HomeController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}