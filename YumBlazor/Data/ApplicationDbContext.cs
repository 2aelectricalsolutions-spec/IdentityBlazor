using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace YumBlazor.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Models.Category> Categories { get; set; } = null!;
        public DbSet<Models.Product> Products { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure the relationship between Product and Category
            modelBuilder.Entity<Models.Category>()
                .HasData(
                    new Models.Category { CategoryId = 1, Name = "Beverages" },
                    new Models.Category { CategoryId = 2, Name = "Snacks" },
                    new Models.Category { CategoryId = 3, Name = "Desserts" }
                );
        }
    }
}
