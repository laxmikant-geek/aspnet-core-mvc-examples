using Microsoft.AspNetCore.Mvc;

namespace RequestLifeCycle.Controllers;

public class HomeController : Controller
{
    // GET /  ->  returns a ViewResult that the Razor engine renders to HTML.
    public IActionResult Index() => View();

    // GET /Home/Ping?name=Ada  ->  model binding fills `name` from the query
    // string; returns JSON serialized with System.Text.Json.
    [HttpGet]
    public IActionResult Ping([FromQuery] string name = "world")
    {
        return Json(new { message = $"Hello, {name}", at = DateTime.UtcNow });
    }

    public IActionResult Error() =>
        Problem("Something went wrong while handling the request.");
}
