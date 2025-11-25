using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Home_Service_Marketplace.Models;

namespace Home_Service_Marketplace.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Models.ServiceProvider> ServiceProviders { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ServiceProviderCategory> ServiceProviderCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships
            builder.Entity<Models.ServiceProvider>()
                .HasOne(sp => sp.User)
                .WithOne()
                .HasForeignKey<Models.ServiceProvider>(sp => sp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Service>()
                .HasOne(s => s.ServiceProvider)
                .WithMany(sp => sp.Services)
                .HasForeignKey(s => s.ServiceProviderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Service>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Job>()
                .HasOne(j => j.Customer)
                .WithMany(u => u.JobsAsCustomer)
                .HasForeignKey(j => j.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Job>()
                .HasOne(j => j.ServiceProvider)
                .WithMany(sp => sp.Jobs)
                .HasForeignKey(j => j.ServiceProviderId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.Service)
                .WithMany(s => s.Jobs)
                .HasForeignKey(j => j.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.Job)
                .WithMany(j => j.Reviews)
                .HasForeignKey(r => r.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Customer)
                .WithMany(u => u.ReviewsGiven)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.ServiceProvider)
                .WithMany(u => u.ReviewsReceived)
                .HasForeignKey(r => r.ServiceProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ServiceProviderCategory>()
                .HasOne(spc => spc.ServiceProvider)
                .WithMany(sp => sp.Categories)
                .HasForeignKey(spc => spc.ServiceProviderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ServiceProviderCategory>()
                .HasOne(spc => spc.Category)
                .WithMany(c => c.ServiceProviders)
                .HasForeignKey(spc => spc.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            SeedCategories(builder);
        }

        private void SeedCategories(ModelBuilder builder)
        {
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Plumbing", Description = "Pipe repairs, leaks, installations", Icon = "fa-wrench", CreatedAt = DateTime.UtcNow },
                new Category { Id = 2, Name = "Electrical", Description = "Wiring, outlets, lighting", Icon = "fa-bolt", CreatedAt = DateTime.UtcNow },
                new Category { Id = 3, Name = "Handyman", Description = "General repairs and maintenance", Icon = "fa-tools", CreatedAt = DateTime.UtcNow },
                new Category { Id = 4, Name = "HVAC", Description = "Heating, ventilation, air conditioning", Icon = "fa-thermometer-half", CreatedAt = DateTime.UtcNow },
                new Category { Id = 5, Name = "Painting", Description = "Interior and exterior painting", Icon = "fa-paint-brush", CreatedAt = DateTime.UtcNow },
                new Category { Id = 6, Name = "Carpentry", Description = "Woodwork, furniture, repairs", Icon = "fa-hammer", CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
