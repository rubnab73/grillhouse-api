using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace GrillHouse.Api.Data;

public static class MenuSeeder
{

        public static async Task SeedRolesAndAdminAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<AppUser> userManager)
    {
        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "chef@grillhouse.local";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Head Grillmaster",
                EmailConfirmed = true
            };

            var created = await userManager.CreateAsync(admin, "GrillAdmin@123");
            if (created.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
    public static async Task SeedMenuAsync(GrillHouseDbContext db)
    {
        await db.Database.MigrateAsync();
        if (await db.Categories.AnyAsync()) return;

        var steaks  = new MenuCategory { Name = "Steaks & Chops",   DisplayOrder = 1 };
        var bbq     = new MenuCategory { Name = "Smoked BBQ",       DisplayOrder = 2 };
        var burgers = new MenuCategory { Name = "Flame Burgers",    DisplayOrder = 3 };
        var sides   = new MenuCategory { Name = "Charred Sides",    DisplayOrder = 4 };
        var drinks  = new MenuCategory { Name = "Craft Drinks",     DisplayOrder = 5 };

        db.Categories.AddRange(steaks, bbq, burgers, sides, drinks);

        db.Dishes.AddRange(
            new Dish { Name = "Ribeye 300g",           Description = "Dry-aged ribeye, herb butter, sea salt.",            Price = 26.00m, PrepMinutes = 22, SpiceLevel = SpiceLevel.None,   Category = steaks },
            new Dish { Name = "Sirloin Peppercorn",    Description = "Char-grilled sirloin, crushed black pepper jus.",    Price = 22.50m, PrepMinutes = 20, SpiceLevel = SpiceLevel.Mild,   Category = steaks },
            new Dish { Name = "Lamb Cutlets",          Description = "Rosemary garlic marinade, blistered cherry tomatoes.",Price = 24.00m, PrepMinutes = 18, SpiceLevel = SpiceLevel.Mild,   Category = steaks },

            new Dish { Name = "Hickory Pork Ribs",     Description = "Half rack slow-smoked 6 hours, house glaze.",      Price = 19.50m, PrepMinutes = 15, SpiceLevel = SpiceLevel.Mild,   Category = bbq },
            new Dish { Name = "Texas Beef Brisket",    Description = "Oak-smoked brisket slices, pickled jalapenos.",    Price = 21.00m, PrepMinutes = 12, SpiceLevel = SpiceLevel.Medium, Category = bbq },
            new Dish { Name = "Nashville Hot Wings",   Description = "6 smoked wings tossed in cayenne chili oil.",      Price = 11.50m, PrepMinutes = 14, SpiceLevel = SpiceLevel.Hot,    Category = bbq },

            new Dish { Name = "Smokehouse Smash",      Description = "Double beef patty, smoked gouda, crispy shallots.",Price = 13.00m, PrepMinutes = 12, SpiceLevel = SpiceLevel.None,   Category = burgers },
            new Dish { Name = "Chipotle Flame Burger", Description = "Charred beef, chipotle mayo, pepper jack.",        Price = 13.75m, PrepMinutes = 13, SpiceLevel = SpiceLevel.Hot,    Category = burgers },
            new Dish { Name = "Charred Chicken Brioche",Description = "Grilled thigh, garlic slaw, pickles.",            Price = 12.25m, PrepMinutes = 14, SpiceLevel = SpiceLevel.Mild,   Category = burgers },

            new Dish { Name = "Truffle Grill Fries",   Description = "Hand-cut fries, parmesan, rosemary salt.",         Price = 5.50m,  PrepMinutes = 8,  SpiceLevel = SpiceLevel.None,   Category = sides },
            new Dish { Name = "Charred Street Corn",   Description = "Grilled corn cob, chili lime butter, cotija.",     Price = 6.00m,  PrepMinutes = 10, SpiceLevel = SpiceLevel.Medium, Category = sides },
            new Dish { Name = "Smoked Mac & Cheese",   Description = "Aged cheddar bake with toasted breadcrumbs.",      Price = 7.25m,  PrepMinutes = 10, SpiceLevel = SpiceLevel.None,   Category = sides, IsAvailable = false },

            new Dish { Name = "Smoked Peach Iced Tea", Description = "House-brewed black tea with charred peach syrup.", Price = 4.25m,  PrepMinutes = 3,  SpiceLevel = SpiceLevel.None,   Category = drinks },
            new Dish { Name = "Ginger Lime Fizz",      Description = "Fresh ginger beer, pressed lime, mint.",           Price = 4.50m,  PrepMinutes = 3,  SpiceLevel = SpiceLevel.Mild,   Category = drinks },
            new Dish { Name = "Sparkling Water",       Description = "500ml chilled mineral water.",                     Price = 2.50m,  PrepMinutes = 1,  SpiceLevel = SpiceLevel.None,   Category = drinks }
        );

        await db.SaveChangesAsync();
    }
}