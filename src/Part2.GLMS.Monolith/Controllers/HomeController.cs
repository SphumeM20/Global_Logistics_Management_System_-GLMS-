using Microsoft.AspNetCore.Mvc;

namespace Part2.GLMS.Monolith.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
