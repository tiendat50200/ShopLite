using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopLite.Models;

namespace ShopLite.Data;
public static class Seed
{
    public static async Task RunAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleMgr.RoleExistsAsync("Admin"))
            await roleMgr.CreateAsync(new IdentityRole("Admin"));

        var admin = await userMgr.Users.FirstOrDefaultAsync(u => u.UserName == "admin@shop.com");
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = "admin@shop.com", Email = "admin@shop.com", FullName = "Site Admin", EmailConfirmed = true };
            await userMgr.CreateAsync(admin, "Admin@123");
            await userMgr.AddToRoleAsync(admin, "Admin");
        }

        if (!db.Categories.Any())
        {
            var men = new Category { Name = "Nam", Slug = "nam" };
            var women = new Category { Name = "Nữ", Slug = "nu" };
            var acc = new Category { Name = "Phụ kiện", Slug = "phu-kien" };
            db.Categories.AddRange(men, women, acc);
            await db.SaveChangesAsync();

            var faker = new Faker("vi");
            for (int i = 1; i <= 10; i++)
            {
                var p = new Product
                {
                    Name = $"Áo thun {i}",
                    Slug = $"ao-thun-{i}",
                    SKU = $"TS-{i:000}",
                    Description = faker.Commerce.ProductDescription(),
                    BasePrice = faker.Random.Decimal(120_000, 350_000),
                    CategoryId = i % 2 == 0 ? men.Id : women.Id
                };
                p.Variants.Add(new ProductVariant { Color = "Black", Size = "M", SKU = $"TS-{i:000}-BLK-M", Price = p.BasePrice, Stock = 20 });
                p.Variants.Add(new ProductVariant { Color = "White", Size = "L", SKU = $"TS-{i:000}-WHT-L", Price = p.BasePrice + 20000, Stock = 10 });
                db.Products.Add(p);
            }

            db.Vouchers.Add(new Voucher
            {
                Code = "SALE10",
                Type = VoucherType.Percent,
                Value = 0.10m,
                MinOrderTotal = 300_000,
                StartAt = DateTime.UtcNow.AddDays(-1),
                EndAt = DateTime.UtcNow.AddMonths(1),
                IsActive = true
            });

            await db.SaveChangesAsync();
        }
    }
}
