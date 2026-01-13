using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EventsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("EventsDb")));

builder.Services.AddRazorPages();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/";
        options.AccessDeniedPath = "/";
    });

builder.Services.AddAuthorization();

builder.Services.AddHttpClient<IVenueService, VenueService>(client =>
{
    var baseUrl = builder.Configuration["VenuesApiBaseUrl"] ?? "https://localhost:7088/";
    client.BaseAddress = new Uri(baseUrl);
});


builder.Services.AddHttpClient<ICateringService, CateringService>(client =>
{
    var baseUrl = builder.Configuration["CateringApiBaseUrl"] ?? "http://localhost:5266/";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventsDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();

app.Use(async (ctx, next) =>
{
    if (ctx.User?.Identity?.IsAuthenticated != true)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, "Admin"),
            new Claim(ClaimTypes.Role, "Manager")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        ctx.User = principal;
        await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

    await next();
});

app.UseAuthorization();

app.MapRazorPages();

app.Run();
