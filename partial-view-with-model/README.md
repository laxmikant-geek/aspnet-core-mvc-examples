# Render a Partial View with a Model (ASP.NET Core MVC, .NET 9)

A minimal ASP.NET Core MVC sample showing how to render a strongly-typed partial view.

## What it shows

- Rendering a partial with the `<partial name="_ProductCard" model="item" />` tag helper.
- A strongly-typed partial (`Views/Shared/_ProductCard.cshtml`) declaring `@model Product`.
- Returning a partial from a controller action (`PartialView("_ProductCard", product)`)
  for AJAX/HTMX fragment swaps — see the "Load card #3" button on the Index page.
- A `_ProductCard` reused by both the full-page loop and the AJAX action (single source of truth).

## Project layout

- `Program.cs` — minimal hosting, registers MVC and `IProductService`.
- `Controllers/ProductController.cs` — `Index` renders the list; `Card(id)` returns the fragment.
- `Models/Product.cs` — the view model.
- `Services/ProductService.cs` — in-memory sample data.
- `Views/Product/Index.cshtml` — parent view looping with the `<partial>` tag helper.
- `Views/Shared/_ProductCard.cshtml` — the strongly-typed partial.

## How to run

```bash
dotnet run
```

Then open the printed URL (for example `http://localhost:5000`). The home route maps to
`Product/Index`. Click "Load card #3" to see the partial returned over AJAX via HTMX.

Requires the .NET 9 SDK.

Part of the GeeksArray blog: https://geeksarray.com
