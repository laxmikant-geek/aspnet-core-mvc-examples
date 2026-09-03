using Microsoft.AspNetCore.Mvc;
using PartialViewWithModel.Services;

namespace PartialViewWithModel.Controllers;

public class ProductController(IProductService service) : Controller
{
    public IActionResult Index() => View(service.GetAll());

    // GET /Product/Card/3 -> returns only the _ProductCard fragment (no layout)
    public IActionResult Card(int id)
    {
        var product = service.Find(id);
        if (product is null) return NotFound();
        return PartialView("_ProductCard", product);
    }
}
