using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Campaign> Campaigns => Set<Campaign>();

        //Sqlite decimal text olarak tutuyoruz. Sıralama sorunları çıkmasın diye doubleye çevirdik.
        protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        {
            builder.Properties<decimal>().HaveConversion<double>();
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Kalıtım yerimiz : Tek tablo
            mb.Entity<User>(e =>
            {
                e.HasDiscriminator<string>("Tip").HasValue<Customer>("Customer").HasValue<Courier>("Courier").HasValue<RestaurantOwner>("RestaurantOwner").HasValue<Admin>("Admin");
                e.Property(u => u.Ad).IsRequired().HasMaxLength(100);
                e.Property(u => u.Email).IsRequired().HasMaxLength(150);
                e.HasIndex(u => u.Email).IsUnique();
            });

            mb.Entity<Restaurant>(e => {
                e.Property(r => r.Ad).IsRequired().HasMaxLength(120);
                e.HasOne(r => r.Owner).WithMany(o => o.Restaurants).HasForeignKey(r => r.OwnerId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Category>(e => {
                e.Property(c => c.Ad).IsRequired().HasMaxLength(80);
            });

            mb.Entity<MenuItem>(e => {
                e.Property(m => m.Ad).IsRequired().HasMaxLength(120);
                e.Property(m => m.ResimDosyasi).HasMaxLength(100);
                e.HasOne(m => m.Restaurant).WithMany(r => r.MenuItems).HasForeignKey(m => m.RestaurantId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(m => m.Category).WithMany(c => c.MenuItems).HasForeignKey(m => m.CategoryId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Address>(e => {
                e.HasOne(a => a.Customer).WithMany(c => c.Addresses).HasForeignKey(a => a.CustomerId).OnDelete(DeleteBehavior.Cascade);
            });

            mb.Entity<Order>(e => {
                e.HasOne(o => o.Customer).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Restaurant).WithMany().HasForeignKey(o => o.RestaurantId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Courier).WithMany(c => c.Orders).HasForeignKey(o => o.CourierId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Address).WithMany().HasForeignKey(o => o.AddressId).OnDelete(DeleteBehavior.Restrict);

                //Kapsüllenmiş koleksiyonu EF _items alanına yazıyoruz
                e.HasMany(o => o.Items).WithOne().HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
                e.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

                e.Property(o => o.Durum).HasConversion<string>().HasMaxLength(20);
                e.Ignore(o => o.ToplamTutar);
                e.Ignore(o => o.OdenecekTutar);

            });

            mb.Entity<OrderItem>(e => {
                e.HasOne(i => i.MenuItem).WithMany().HasForeignKey(i => i.MenuItemId).OnDelete(DeleteBehavior.Restrict);
                e.Ignore(i => i.AraToplam);
            });

            mb.Entity<Payment>(e => {
                e.HasOne(p => p.Order).WithMany().HasForeignKey(p => p.OrderId).OnDelete(DeleteBehavior.Cascade);
                e.Property(p => p.Tip).HasConversion<string>().HasMaxLength(20);
            });

            mb.Entity<Review>(e => {
                e.HasOne(r => r.Restaurant).WithMany().HasForeignKey(r => r.RestaurantId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(r => r.Customer).WithMany().HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Campaign>(e =>
            {
                e.Property(c => c.Kod).IsRequired().HasMaxLength(20);
                e.HasIndex(c => c.Kod).IsUnique();
                e.Property(c => c.Etiket).IsRequired().HasMaxLength(30);
                e.Property(c => c.Baslik).IsRequired().HasMaxLength(100);
                e.Property(c => c.Aciklama).HasMaxLength(200);
                e.Property(c => c.RenkBaslangic).HasMaxLength(7);
                e.Property(c => c.RenkBitis).HasMaxLength(7);
            });


        }

    }
}
