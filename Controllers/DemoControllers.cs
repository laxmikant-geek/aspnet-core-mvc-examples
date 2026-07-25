using AspNetCoreMvcExamples.Filters;
using AspNetCoreMvcExamples.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspNetCoreMvcExamples.Controllers;

public class DropdownController : Controller
{
    private static readonly List<SelectListItem> Countries =
    [
        new("India", "IN"), new("United States", "US"), new("Germany", "DE"),
    ];

    private static readonly Dictionary<string, string[]> CitiesByCountry = new()
    {
        ["IN"] = ["Pune", "Bengaluru", "Hyderabad"],
        ["US"] = ["Austin", "Seattle"],
        ["DE"] = ["Berlin", "Munich"],
    };

    public IActionResult Index()
    {
        ViewBag.Countries = Countries;
        return View(new EmployeeForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(EmployeeForm form)
    {
        ViewBag.Countries = Countries;
        if (!ModelState.IsValid) return View(form);
        TempData["Saved"] = $"{form.Name} — {form.Department} ({form.CountryCode})";
        return RedirectToAction(nameof(Index));
    }

    // Cascading source: /Dropdown/Cities?country=IN
    [HttpGet]
    public IActionResult Cities(string country) =>
        Json(CitiesByCountry.TryGetValue(country ?? "", out var cities) ? cities : []);
}

public class ValidationController : Controller
{
    public IActionResult Index() => View(new BookingForm());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(BookingForm form)
    {
        if (!ModelState.IsValid) return View(form);
        TempData["Saved"] = $"Booked {form.CustomerName} for {form.TravelDate:yyyy-MM-dd}";
        return RedirectToAction(nameof(Index));
    }
}

public class RedirectDemoController : Controller
{
    // 302 to another action in this controller
    public IActionResult ToAction() => RedirectToAction("Index", "Products");

    // 301 permanent — old URL that moved for good
    public IActionResult OldPage() => RedirectToActionPermanent("Index", "Products");

    // Absolute URL (external site)
    public IActionResult External() => Redirect("https://geeksarray.com/blog");

    // Only local URLs — safe for returnUrl round-trips
    public IActionResult Local(string? returnUrl) => LocalRedirect(returnUrl ?? "/");

    // Named route
    public IActionResult ByRoute() => RedirectToRoute("product-detail", new { id = 2 });
}

[ServiceFilter<AuditActionFilter>]
public class ProductsController : Controller
{
    public IActionResult Index() => View(Catalog.Products);

    [HttpGet("/products/{id:int}", Name = "product-detail")]
    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]
    public IActionResult Detail(int id)
    {
        var product = Catalog.Products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [TypeFilter<DemoExceptionFilter>]
    public IActionResult Boom() => throw new InvalidOperationException("Demo failure inside an action.");

    // Returns just the card fragment — pair with fetch() to refresh part of a page.
    public IActionResult Card(int id)
    {
        var product = Catalog.Products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : PartialView("_ProductCard", product);
    }
}
