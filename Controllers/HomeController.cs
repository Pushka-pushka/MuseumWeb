using Microsoft.AspNetCore.Mvc;

namespace MuseumWeb.Controllers;

public class HomeController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}