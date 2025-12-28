using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EventsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("EventsDb")));

builder.Services.AddRazorPages();

builder.Services.AddHttpClient<IVenueService, VenueService>(client =>
{
    var baseUrl = builder.Configuration["VenuesApiBaseUrl"] ?? "https://localhost:7088/";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
