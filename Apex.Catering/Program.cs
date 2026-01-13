using Apex.Catering.Data;
using Apex.Catering.Models;
using Apex.Catering.Profiles;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CateringDbContext>(options =>
    options.UseInMemoryDatabase("CateringDb"));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Seed demo data on startup (InMemory DB resets on restart)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CateringDbContext>();
    SeedDemoData(db);
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

static void SeedDemoData(CateringDbContext db)
{
    // If already seeded in this run, do nothing
    if (db.FoodItems.Any() || db.Menus.Any())
        return;

    // ----------------------------
    // Food Items (demo data)
    // ----------------------------
    var foodItems = new List<FoodItem>
    {
        // Pakistan
        new FoodItem { Name = "Chicken Biryani", Price = 9.50m, Description = "Classic Pakistani spiced rice with chicken and aromatic masala." },
        new FoodItem { Name = "Chicken Karahi", Price = 10.50m, Description = "Tomato, ginger, and chilli karahi-style chicken." },
        new FoodItem { Name = "Seekh Kebab (2 pcs)", Price = 6.00m, Description = "Grilled minced meat kebabs with herbs and spices." },
        new FoodItem { Name = "Garlic Naan", Price = 1.50m, Description = "Soft naan bread topped with garlic and butter." },
        new FoodItem { Name = "Raita", Price = 1.00m, Description = "Cooling yogurt sauce, perfect with biryani." },
        new FoodItem { Name = "Gulab Jamun (2 pcs)", Price = 3.00m, Description = "Sweet milk dumplings in syrup." },

        // UK
        new FoodItem { Name = "Fish & Chips", Price = 10.00m, Description = "Battered fish with chips and tartar sauce." },
        new FoodItem { Name = "Shepherd's Pie", Price = 9.00m, Description = "Minced lamb with veg topped with mash." },
        new FoodItem { Name = "Bangers & Mash", Price = 8.50m, Description = "Sausages with mash and onion gravy." },
        new FoodItem { Name = "Sticky Toffee Pudding", Price = 4.50m, Description = "Moist sponge with warm toffee sauce." },

        // Italy
        new FoodItem { Name = "Bruschetta", Price = 5.00m, Description = "Toasted bread with tomato, basil, olive oil." },
        new FoodItem { Name = "Spaghetti Carbonara", Price = 11.00m, Description = "Creamy egg-based sauce with cheese and meat." },
        new FoodItem { Name = "Lasagna", Price = 12.00m, Description = "Layered pasta with rich meat sauce and béchamel." },
        new FoodItem { Name = "Tiramisu", Price = 5.50m, Description = "Coffee dessert with mascarpone and cocoa." },

        // Japan
        new FoodItem { Name = "Ramen Bowl", Price = 12.00m, Description = "Noodle soup with rich broth and toppings." },
        new FoodItem { Name = "Chicken Katsu", Price = 10.50m, Description = "Crispy breaded chicken cutlet." },

        // Mexico
        new FoodItem { Name = "Chicken Tacos (3 pcs)", Price = 8.00m, Description = "Soft tacos with seasoned chicken and fresh toppings." },
        new FoodItem { Name = "Beef Burrito", Price = 9.50m, Description = "Filled burrito with beef, rice, and sauce." },
        new FoodItem { Name = "Churros", Price = 4.00m, Description = "Crispy churros with cinnamon sugar." },

        // Middle East
        new FoodItem { Name = "Chicken Shawarma Wrap", Price = 8.50m, Description = "Shawarma wrap with garlic sauce and salad." },
        new FoodItem { Name = "Falafel (6 pcs)", Price = 6.00m, Description = "Crispy chickpea falafel served with tahini style sauce." },
        new FoodItem { Name = "Hummus", Price = 4.50m, Description = "Creamy hummus dip with olive oil." },
        new FoodItem { Name = "Baklava (2 pcs)", Price = 4.50m, Description = "Sweet layered pastry with nuts and syrup." }
    };

    db.FoodItems.AddRange(foodItems);
    db.SaveChanges();

    var byName = db.FoodItems.ToDictionary(f => f.Name, f => f.Id);

    // ----------------------------
    // Menus
    // ----------------------------
    var menus = new List<Menu>
    {
        new Menu { Title = "Pakistani Wedding Feast" },
        new Menu { Title = "Classic British Comfort" },
        new Menu { Title = "Italian Night" },
        new Menu { Title = "Tokyo Street Eats" },
        new Menu { Title = "Mexican Fiesta" },
        new Menu { Title = "Middle Eastern Mezze" }
    };

    db.Menus.AddRange(menus);
    db.SaveChanges();

    var menuId = db.Menus.ToDictionary(m => m.Title, m => m.Id);

    // ----------------------------
    // Menu ↔ Food Item links
    // ----------------------------
    var links = new List<MenuFoodItem>
    {
        // Pakistani Wedding Feast
        new MenuFoodItem { MenuId = menuId["Pakistani Wedding Feast"], FoodItemId = byName["Chicken Biryani"] },
        new MenuFoodItem { MenuId = menuId["Pakistani Wedding Feast"], FoodItemId = byName["Chicken Karahi"] },
        new MenuFoodItem { MenuId = menuId["Pakistani Wedding Feast"], FoodItemId = byName["Seekh Kebab (2 pcs)"] },
        new MenuFoodItem { MenuId = menuId["Pakistani Wedding Feast"], FoodItemId = byName["Garlic Naan"] },
        new MenuFoodItem { MenuId = menuId["Pakistani Wedding Feast"], FoodItemId = byName["Raita"] },
        new MenuFoodItem { MenuId = menuId["Pakistani Wedding Feast"], FoodItemId = byName["Gulab Jamun (2 pcs)"] },

        // Classic British Comfort
        new MenuFoodItem { MenuId = menuId["Classic British Comfort"], FoodItemId = byName["Fish & Chips"] },
        new MenuFoodItem { MenuId = menuId["Classic British Comfort"], FoodItemId = byName["Shepherd's Pie"] },
        new MenuFoodItem { MenuId = menuId["Classic British Comfort"], FoodItemId = byName["Bangers & Mash"] },
        new MenuFoodItem { MenuId = menuId["Classic British Comfort"], FoodItemId = byName["Sticky Toffee Pudding"] },

        // Italian Night
        new MenuFoodItem { MenuId = menuId["Italian Night"], FoodItemId = byName["Bruschetta"] },
        new MenuFoodItem { MenuId = menuId["Italian Night"], FoodItemId = byName["Spaghetti Carbonara"] },
        new MenuFoodItem { MenuId = menuId["Italian Night"], FoodItemId = byName["Lasagna"] },
        new MenuFoodItem { MenuId = menuId["Italian Night"], FoodItemId = byName["Tiramisu"] },

        // Tokyo Street Eats
        new MenuFoodItem { MenuId = menuId["Tokyo Street Eats"], FoodItemId = byName["Ramen Bowl"] },
        new MenuFoodItem { MenuId = menuId["Tokyo Street Eats"], FoodItemId = byName["Chicken Katsu"] },

        // Mexican Fiesta
        new MenuFoodItem { MenuId = menuId["Mexican Fiesta"], FoodItemId = byName["Chicken Tacos (3 pcs)"] },
        new MenuFoodItem { MenuId = menuId["Mexican Fiesta"], FoodItemId = byName["Beef Burrito"] },
        new MenuFoodItem { MenuId = menuId["Mexican Fiesta"], FoodItemId = byName["Churros"] },

        // Middle Eastern Mezze
        new MenuFoodItem { MenuId = menuId["Middle Eastern Mezze"], FoodItemId = byName["Chicken Shawarma Wrap"] },
        new MenuFoodItem { MenuId = menuId["Middle Eastern Mezze"], FoodItemId = byName["Falafel (6 pcs)"] },
        new MenuFoodItem { MenuId = menuId["Middle Eastern Mezze"], FoodItemId = byName["Hummus"] },
        new MenuFoodItem { MenuId = menuId["Middle Eastern Mezze"], FoodItemId = byName["Baklava (2 pcs)"] }
    };

    db.MenuFoodItems.AddRange(links);
    db.SaveChanges();
}
