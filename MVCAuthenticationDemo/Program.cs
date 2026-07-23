using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MVCAuthenticationDemo.Data;
using MVCAuthenticationDemo.Services.Interfaces;
using MVCAuthenticationDemo.Services.ServiceLayer;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate:
        "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try //for serilog purpose using try catch 
{
    Log.Information("Application Starting...");

    var builder = WebApplication.CreateBuilder(args);


    // Use Serilog
  
    builder.Host.UseSerilog();

   
    // Database

    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbContext")));

   
    // Dependency Injection

    builder.Services.AddScoped<UserInterface, UserService>();

   
    // MVC
 
    builder.Services.AddControllersWithViews();

   
    // Cookie Authentication
 
    builder.Services.AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)

        .AddCookie(options =>
        {
            options.LoginPath = "/Account/Login";

            options.AccessDeniedPath = "/Account/AccessDenied";

            options.ExpireTimeSpan = TimeSpan.FromMinutes(30);

            options.SlidingExpiration = true;
        });

    builder.Services.AddAuthorization();

    var app = builder.Build();

   
    // Middleware
 

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");

        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication();

    app.UseAuthorization();

    
    // Default Route
   

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Account}/{action=Login}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
}
finally
{
    Log.Information("Application Closed.");

    Log.CloseAndFlush();
}