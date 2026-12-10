using Microsoft.EntityFrameworkCore;
using FAQs_App.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<FaqsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FaqsContext")));

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.AppendTrailingSlash = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "topic_and_category",
    pattern: "{controller=Home}/{action=Index}/topic/{topic}/category/{category}");

app.MapControllerRoute(
    name: "topic",
    pattern: "{controller=Home}/{action=Index}/topic/{topic}");

app.MapControllerRoute(
    name: "category",
    pattern: "{controller=Home}/{action=Index}/category/{category}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();