using Microsoft.AspNetCore.Mvc;

namespace MvcMovie.Controllers;

public class HelloWorldController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Welcome(string name = "Student", int numTimes = 1)
    {

        ViewData["Message"] = $"Hello, {name}!";
        ViewData["NumTimes"] = Math.Clamp(numTimes, 1, 20);

        return View();
    }
}
