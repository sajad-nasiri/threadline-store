using Microsoft.EntityFrameworkCore;
using Threadline.Domain;
namespace Threadline.Infrastructure;
public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<StoreOrder> Orders => Set<StoreOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(12,2);
        modelBuilder.Entity<Product>().Property(x => x.OldPrice).HasPrecision(12,2);
        modelBuilder.Entity<Product>().Property(x => x.Sizes).HasColumnType("text[]");
        modelBuilder.Entity<StoreOrder>().Property(x => x.Total).HasPrecision(12,2);
        modelBuilder.Entity<StoreOrder>().HasMany(x => x.Items).WithOne().HasForeignKey(x => x.StoreOrderId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<StoreOrder>().HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(12,2);
        var seedDate = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc);
        modelBuilder.Entity<Product>().HasData(
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000001"), Name="Heavyweight Box Tee", Slug="heavyweight-box-tee", Category="T-Shirts", Price=38, OldPrice=48, Color="Chalk", ImageUrl="https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=1000&q=85", Description="Premium heavyweight cotton tee with a relaxed boxy fit.", Sizes=["XS","S","M","L","XL"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000002"), Name="Studio Zip Hoodie", Slug="studio-zip-hoodie", Category="Hoodies", Price=84, Color="Oat milk", ImageUrl="https://images.unsplash.com/photo-1556821840-3a63f95609a7?auto=format&fit=crop&w=1000&q=85", Description="Soft brushed fleece and an oversized silhouette.", Sizes=["S","M","L","XL"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000003"), Name="Utility Cargo Pant", Slug="utility-cargo-pant", Category="Bottoms", Price=92, Color="Stone", ImageUrl="https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=1000&q=85", Description="Relaxed utility pant with considered pockets.", Sizes=["28","30","32","34","36"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000004"), Name="Everyday Crewneck", Slug="everyday-crewneck", Category="Sweatshirts", Price=68, Color="Cloud", ImageUrl="https://images.unsplash.com/photo-1578681994506-b8f463449011?auto=format&fit=crop&w=1000&q=85", Description="Your daily layer: clean lines and a soft hand-feel.", Sizes=["S","M","L","XL"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000005"), Name="Graphic Signal Tee", Slug="graphic-signal-tee", Category="T-Shirts", Price=42, Color="Butter", ImageUrl="https://images.unsplash.com/photo-1503341504253-dff4815485f1?auto=format&fit=crop&w=1000&q=85", Description="A relaxed tee with a subtle statement graphic.", Sizes=["XS","S","M","L","XL"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000006"), Name="Weekend Pullover", Slug="weekend-pullover", Category="Hoodies", Price=78, Color="Sage", ImageUrl="https://images.unsplash.com/photo-1578681994506-b8f463449011?auto=format&fit=crop&w=1000&q=85", Description="A generous pullover hoodie in a muted seasonal color.", Sizes=["S","M","L","XL"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000007"), Name="Relaxed Denim", Slug="relaxed-denim", Category="Bottoms", Price=88, Color="Washed blue", ImageUrl="https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=1000&q=85", Description="A laid-back denim cut with a relaxed rise.", Sizes=["28","30","32","34"], CreatedAtUtc=seedDate },
          new Product { Id=Guid.Parse("10000000-0000-0000-0000-000000000008"), Name="Canvas Cap", Slug="canvas-cap", Category="Accessories", Price=28, Color="Natural", ImageUrl="https://images.unsplash.com/photo-1588850561407-ed78c282e89b?auto=format&fit=crop&w=1000&q=85", Description="A low-profile canvas cap to finish the everyday uniform.", Sizes=["ONE SIZE"], CreatedAtUtc=seedDate }
        );
    }
}
