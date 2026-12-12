using EcommerceMvc.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMvc.DAL.Data;

public static class DbSeeder
{
    /// <summary>Inserts demo data on the first run only.</summary>
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        var electronics = new Category { Name = "Electronics" };
        var books = new Category { Name = "Books" };
        var clothing = new Category { Name = "Clothing" };

        db.Products.AddRange(
            new Product { Name = "Laptop", Price = 25000, Category = electronics, Description = "14-inch, 16 GB RAM" },
            new Product { Name = "Phone", Price = 12000, Category = electronics },
            new Product { Name = "Headphones", Price = 1500, Category = electronics },
            new Product { Name = "C# in Depth", Price = 900, Category = books },
            new Product { Name = "Clean Code", Price = 750, Category = books },
            new Product { Name = "Hoodie", Price = 600, Category = clothing },
            new Product { Name = "Tablet", Price = 9000, Category = electronics },
            new Product { Name = "Smart Watch", Price = 3500, Category = electronics },
            new Product { Name = "Keyboard", Price = 800, Category = electronics },
            new Product { Name = "Monitor", Price = 6500, Category = electronics },
            new Product { Name = "Refactoring", Price = 850, Category = books },
            new Product { Name = "The Pragmatic Programmer", Price = 820, Category = books },
            new Product { Name = "Design Patterns", Price = 950, Category = books },
            new Product { Name = "Jeans", Price = 700, Category = clothing },
            new Product { Name = "T-Shirt", Price = 250, Category = clothing },
            new Product { Name = "Jacket", Price = 1800, Category = clothing },
            new Product { Name = "Sneakers", Price = 2200, Category = clothing },
            new Product { Name = "Backpack", Price = 900, Category = clothing });
        await db.SaveChangesAsync();
    }
}
