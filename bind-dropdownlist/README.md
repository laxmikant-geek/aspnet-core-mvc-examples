# Bind a DropDownList in ASP.NET Core MVC

A minimal ASP.NET Core MVC app on **.NET 9** that demonstrates binding a
`<select>` dropdown with a strongly-typed view model.

## What it shows

- A strongly-typed `ProductViewModel` holding the selected value and the option lists.
- The modern `<select asp-for="CategoryId" asp-items="Model.Categories">` tag helper.
- Populating a dropdown from a service (`ICategoryService`) instead of `ViewBag`.
- A `-- Select a category --` default option plus `[Range]` validation with `asp-validation-for`.
- Binding an enum (`ProductStatus`) to a dropdown.
- Preselecting a value and reading the posted id back in the `[HttpPost]` action.

## Run it

```bash
dotnet run
```

Then open the URL shown in the console (for example `http://localhost:5000`).
Submit with no category selected to see validation; pick one and submit to see
the posted values echoed back.

## Files

- `Program.cs` — minimal hosting, registers MVC and `ICategoryService`.
- `Controllers/HomeController.cs` — GET/POST actions and list population.
- `Models/ProductViewModel.cs` — view model and `ProductStatus` enum.
- `Services/CategoryService.cs` — in-memory stand-in for an EF Core 9 / SQL Server 2022 query.
- `Views/Home/Index.cshtml` — the form with the select tag helpers.

Part of the GeeksArray blog: https://geeksarray.com
