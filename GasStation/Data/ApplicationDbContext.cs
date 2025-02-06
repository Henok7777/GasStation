using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GasStation.Models;
using System.Reflection.Emit;

namespace GasStation.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Station> Stations { get; set; }
        public DbSet<Product> Products { get; set; } 
        public DbSet<Order> Orders { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Pumper> Pumpers { get; set; }
        public DbSet<Customer> Customers { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure auto-incrementing Id for ApplicationUser
            builder.Entity<ApplicationUser>()
                .Property(u => u.Id)
                .ValueGeneratedOnAdd();

            builder.Entity<Station>()
            .Property(s => s.StationId)
            .ValueGeneratedOnAdd();

            // Define relationship for RegisteredBy
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.RegisteredBy)
                .WithMany()
                .HasForeignKey(u => u.RegisteredById)
                .OnDelete(DeleteBehavior.Cascade); // from restrict to cascade

            // Set a Created time for each user and station
            builder.Entity<ApplicationUser>()
                .Property(u => u.CreatedTime)
                .HasDefaultValueSql("GETDATE()");

            builder.Entity<Station>()
                .Property(s => s.CreatedTime)
                .HasDefaultValueSql("GETDATE()");

            // Explicitly configure discriminator for TPH
            builder.Entity<ApplicationUser>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<ApplicationUser>("ApplicationUser");

            // OrderQueue relationships
            builder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.Station)
                .WithMany()
                .HasForeignKey(o => o.StationID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductID)
                .OnDelete(DeleteBehavior.Restrict);

            // Ensure a customer can only have one active order
            builder.Entity<Order>()
                .HasIndex(o => o.CustomerId)
                .IsUnique();

            // Manager relationships
            //builder.Entity<Manager>()
                //.HasOne(m => m.Managers)
                //.WithMany()
                //.HasForeignKey(m => m.UserId)
                //.OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Manager>()
                .HasOne(m => m.Station)
                .WithMany()
                .HasForeignKey(m => m.StationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Manager>()
                .HasOne(m => m.RegisteredBy)
                .WithMany()
                .HasForeignKey(m => m.RegisteredBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Pumper relationships
            //builder.Entity<Pumper>()
            //    .HasOne(p => p.Pumpers)
            //    .WithMany()
            //    .HasForeignKey(p => p.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Pumper>()
                .HasOne(p => p.Station)
                .WithMany()
                .HasForeignKey(p => p.StationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Pumper>()
                .HasOne(p => p.RegisteredBy)
                .WithMany()
                .HasForeignKey(p => p.RegisteredBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Customize table names
            builder.Entity<ApplicationUser>(entity => { entity.ToTable("Users"); });
            builder.Entity<ApplicationRole>(entity => { entity.ToTable("Roles"); });

            builder.Entity<IdentityUserRole<int>>(entity => { entity.ToTable("UserRoles"); });
            builder.Entity<IdentityUserClaim<int>>(entity => { entity.ToTable("UserClaims"); });
            builder.Entity<IdentityUserLogin<int>>(entity => { entity.ToTable("UserLogins"); });
            builder.Entity<IdentityRoleClaim<int>>(entity => { entity.ToTable("RoleClaims"); });
            builder.Entity<IdentityUserToken<int>>(entity => { entity.ToTable("UserTokens"); });
        }
    }
}
