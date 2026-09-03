# ASP.NET Core MVC Request Life Cycle (.NET 9)

A tiny MVC app that makes the request life cycle visible: an ordered middleware
pipeline, a custom timing middleware, an action filter, and a controller that
returns both a rendered view and JSON.

## What it shows

- **`Program.cs`** — the ordered pipeline: exception handling, HSTS, HTTPS
  redirection, static files, custom middleware, routing, authentication,
  authorization, then the controller endpoint.
- **`Middleware/RequestTimingMiddleware.cs`** — a conventional middleware that
  times each request (code before `await next` runs on the way in, code after it
  on the way out) and adds an `X-Response-Time-ms` response header.
- **`Filters/LogActionFilter.cs`** — an `IActionFilter` that logs immediately
  before and after the action method, inside endpoint execution.
- **`Controllers/HomeController.cs`** — `Index()` returns a `ViewResult`
  (rendered by Razor); `Ping()` shows model binding from the query string and a
  `JsonResult` serialized with `System.Text.Json`.

## How to run

```bash
dotnet run
```

Then open the printed HTTPS URL. Visit `/` for the rendered view and
`/Home/Ping?name=Ada` for the JSON endpoint. Watch the console for the timing
and action-filter log lines, and inspect the `X-Response-Time-ms` response header.

Requires the .NET 9 SDK.

Part of the GeeksArray blog: https://geeksarray.com
