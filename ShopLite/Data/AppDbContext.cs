using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopLite.Models;

namespace ShopLite.Data;
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<Media> Media => Set<Media>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<OrderHistory> OrderHistories => Set<OrderHistory>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Category>()
            .HasOne(x => x.Parent)
            .WithMany(x => x!.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Product>()
            .HasIndex(x => x.SKU).IsUnique();

        b.Entity<ProductVariant>()
            .HasIndex(v => v.SKU).IsUnique();

        b.Entity<Voucher>()
            .HasIndex(v => v.Code).IsUnique();
    }
}
