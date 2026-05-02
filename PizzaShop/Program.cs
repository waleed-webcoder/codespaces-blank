using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PizzaShop.Data;
using PizzaShop.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register the database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// NEW: Register ASP.NET Core Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// --- SEED DATA SCRIPT START ---
// --- SEED DATA SCRIPT START ---
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PizzaShop.Data.ApplicationDbContext>();
    
    // Clear the old placeholder data
    if (context.Pizzas.Any())
    {
        context.Pizzas.RemoveRange(context.Pizzas);
        context.SaveChanges();
    }

    // Seed the VIP Menu
    if (!context.Pizzas.Any())
    {
        context.Pizzas.AddRange(
            new Pizza { Name = "Classic Margherita", Description = "San Marzano tomato sauce, fresh mozzarella di bufala, basil, and extra virgin olive oil.", Price = 14.99m, ImageUrl = "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "Spicy Pepperoni", Description = "Double layer of premium cured pepperoni, mozzarella, and hot honey drizzle.", Price = 16.99m, ImageUrl = "https://images.unsplash.com/photo-1628840042765-356cda07504e?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "Truffle Mushroom", Description = "Wild roasted mushrooms, garlic ricotta base, thyme, and white truffle oil.", Price = 19.99m, ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "Prosciutto & Arugula", Description = "Thinly sliced prosciutto di Parma, fresh baby arugula, and shaved parmesan.", Price = 18.99m, ImageUrl = "https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "BBQ Chicken", Description = "Wood-fired chicken, house BBQ sauce, red onions, and smoked gouda.", Price = 17.49m, ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "Carnivore Supreme", Description = "Italian sausage, smoked bacon, pepperoni, and ground beef on a rich marinara base.", Price = 21.99m, ImageUrl = "https://images.unsplash.com/photo-1604382354936-07c5d9983bd3?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "Roasted Veggie", Description = "Fire-roasted bell peppers, zucchini, red onions, black olives, and feta cheese.", Price = 15.99m, ImageUrl = "https://images.unsplash.com/photo-1585238342024-78d387f4a707?auto=format&fit=crop&w=500&h=400" },
            new Pizza { Name = "Quattro Formaggi", Description = "A rich blend of mozzarella, gorgonzola, fontina, and parmigiano-reggiano.", Price = 18.49m, ImageUrl = "https://images.unsplash.com/photo-1573821663912-569905455b1c?auto=format&fit=crop&w=500&h=400" }
        );
        context.SaveChanges();
    }
}
// --- SEED DATA SCRIPT END ---
// --- SEED DATA SCRIPT END ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// NEW: Authentication must come BEFORE Authorization
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// NEW: Map the built-in Identity UI pages
app.MapRazorPages(); 

app.Run();