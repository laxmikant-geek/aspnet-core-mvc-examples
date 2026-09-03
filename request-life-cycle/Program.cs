using RequestLifeCycle.Filters;
using RequestLifeCycle.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register MVC and make the logging action filter available to controllers.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<LogActionFilter>();
});
builder.Services.AddScoped<LogActionFilter>();

var app = builder.Build();

// The middleware pipeline. Order defines behavior:
// a request travels down this list, the response travels back up.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error"); // outermost: wraps everything below
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Custom middleware runs early so it times the whole request.
app.UseMiddleware<RequestTimingMiddleware>();

app.UseRouting();          // match the URL to an endpoint
app.UseAuthentication();   // who is the user?
app.UseAuthorization();    // are they allowed?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
