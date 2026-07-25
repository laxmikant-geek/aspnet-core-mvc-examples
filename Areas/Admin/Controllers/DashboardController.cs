using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreMvcExamples.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Stats = new Dictionary<string, int>
        {
            ["Products"] = Models.Catalog.Products.Count,
            ["Out of stock"] = Models.Catalog.Products.Count(p => p.Stock == 0),
        };
        return View();
    }
}
