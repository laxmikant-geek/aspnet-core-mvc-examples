# ASP.NET Core MVC Examples

A single .NET 10 MVC application demonstrating the core building blocks of ASP.NET Core MVC, one topic per controller. Each topic has a companion deep-dive article on [geeksarray.com](https://geeksarray.com/blog).

## What's inside

| Topic | Code | Article focus |
|---|---|---|
| Request life cycle | `Middleware/RequestTimingMiddleware.cs` | Middleware → routing → filters → action → result, made visible in logs |
| DropDownList binding | `Controllers/DemoControllers.cs` (`DropdownController`), `Views/Dropdown` | Select tag helper, enum selects, cascading dropdowns with `fetch` |
| Custom validation | `Validation/FutureDateAttribute.cs`, `Views/Validation` | `ValidationAttribute` + `IClientModelValidator` with a jQuery adapter |
| Redirects | `RedirectDemoController` | `RedirectToAction`, 301 vs 302, `LocalRedirect`, named routes |
| Areas | `Areas/Admin` | Area routing with `{area:exists}`, cross-area links |
| Filters | `Filters/DemoFilters.cs` | Global result filter, DI-injected action filter, exception filter |
| Partial views | `Views/Shared/_ProductCard.cshtml` | `<partial>` tag helper, name resolution |
| Partial + model | `ProductsController.Card` | `PartialViewResult` + AJAX fragment refresh |

## Run it

```bash
dotnet run
```

Then browse:

- `/Products` — product cards rendered via a shared partial
- `/products/2` — attribute-routed detail with `[ResponseCache]`
- `/Products/Card/2` — the card fragment alone (`PartialViewResult`)
- `/Dropdown` — bound selects incl. cascading city list (`/Dropdown/Cities?country=IN`)
- `/Validation` — the `[FutureDate]` custom validator, server + client side
- `/Admin/Dashboard` — the Admin area
- `/RedirectDemo/ToAction`, `/OldPage`, `/ByRoute` — the redirect family
- `/Products/Boom` — exception filter returning ProblemDetails

Watch the console while you click around: the timing middleware and audit filter log every request's path through the pipeline.

## Requirements

- .NET 10 SDK
