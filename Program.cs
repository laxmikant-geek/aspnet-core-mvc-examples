using AspNetCoreMvcExamples.Filters;
using AspNetCoreMvcExamples.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<AuditActionFilter>();
builder.Services.AddControllersWithViews(options =>
{
    // Global filter: every response gets the X-Served-By header.
    options.Filters.Add<ServerStampResultFilter>();
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseMiddleware<RequestTimingMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

// Area routes first, then the conventional default.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
