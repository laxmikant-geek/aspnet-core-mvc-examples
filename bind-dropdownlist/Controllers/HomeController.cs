using System.ComponentModel.DataAnnotations;
using BindDropDownList.Models;
using BindDropDownList.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BindDropDownList.Controllers;

public class HomeController(ICategoryService categoryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new ProductViewModel { CategoryId = 2 }; // preselect "Phones"
        await PopulateListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(model);
            return View(model);
        }

        // model.CategoryId and model.Status now hold the posted values.
        TempData["Message"] =
            $"Saved '{model.Name}' in category {model.CategoryId} ({model.Status}).";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateListsAsync(ProductViewModel model)
    {
        var categories = await categoryService.GetCategoriesAsync();
        model.Categories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });

        model.Statuses = BuildEnumOptions<ProductStatus>();
    }

    // In a Razor view you would simply call Html.GetEnumSelectList<T>().
    // From a controller we project the enum members ourselves, honoring
    // any [Display(Name = "...")] on the members.
    private static IEnumerable<SelectListItem> BuildEnumOptions<TEnum>()
        where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Select(value =>
        {
            var name = value.ToString();
            var display = typeof(TEnum)
                .GetField(name)?
                .GetCustomAttributes(typeof(DisplayAttribute), false)
                .Cast<DisplayAttribute>()
                .FirstOrDefault()?.Name;

            return new SelectListItem
            {
                Value = Convert.ToInt32(value).ToString(),
                Text = display ?? name
            };
        });
}
