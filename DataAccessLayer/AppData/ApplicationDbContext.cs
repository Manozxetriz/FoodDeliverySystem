using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.AppData
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Menuitems> Menuitem { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItems> Orderitem { get; set; }

        public DbSet<Driver> Drivers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // VERY IMPORTANT: call base to configure Identity models
            base.OnModelCreating(modelBuilder);

            // Configure enum OrderStatus to be stored as string
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();

           
        }

    }
}
