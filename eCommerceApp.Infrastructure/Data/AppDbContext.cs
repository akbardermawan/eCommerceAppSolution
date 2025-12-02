
using System.Reflection.Emit;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Entities.Cart;
using eCommerceApp.Domain.Entities.Identity;
using eCommerceApp.Domain.Entities.Order;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;



//dotnet ef migrations add RefreshTokenUpdate \
//  --project eCommerceApp.Infrastructure \
//  --startup-project eCommerceApp.Api


//dotnet ef database update \
//  --project eCommerceApp.Infrastructure \
//  --startup-project eCommerceApp.Api


namespace eCommerceApp.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }
        public DbSet<CartEntity> Carts { get; set; }


        public DbSet<OrderEntity> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ShippingAddress> ShippingAddresses { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Static GUID untuk memastikan model tidak berubah
            var adminRoleId = "a1111111-1111-1111-1111-111111111111";
            var userRoleId = "b2222222-2222-2222-2222-222222222222";

            builder.Entity<PaymentMethod>()
           .HasData(
                new PaymentMethod
                {
                    Id = new Guid("11111111-1111-1111-1111-111111111111"),
                    Name = "Credit Card"
                },
                new PaymentMethod
                {
                    Id = new Guid("22222222-2222-2222-2222-222222222222"),
                    Name = "Bank Transfer"
                },
                new PaymentMethod
                {
                    Id = new Guid("33333333-3333-3333-3333-333333333333"),
                    Name = "Cash on Delivery"
                }
               );

            builder.Entity<IdentityRole>()
            .HasData(
                new IdentityRole
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                }, new IdentityRole
                {
                    Id = userRoleId,
                    Name = "User",
                    NormalizedName = "USER"
                }
                );

            // One-to-many: Category -> Products
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // One-to-many Order -> OrderItems
            builder.Entity<OrderEntity>()
                .HasMany(o => o.OrderItems)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-one Order -> ShippingAddress
           builder.Entity<OrderEntity>()
                .HasOne(o => o.ShippingAddress)
                .WithOne(sa => sa.Order)
                .HasForeignKey<ShippingAddress>(sa => sa.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}



