using Microsoft.EntityFrameworkCore;
using WatchListApp.Models;

namespace WatchListApp.Data
{
    public class WatchListDbContext : DbContext
    {
        public WatchListDbContext(DbContextOptions<WatchListDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WatchListItem> WatchListItems { get; set; }
        public DbSet<ShowDetail> ShowDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.PasswordHash).IsRequired();
            });

            // WatchListItem entity configuration
            modelBuilder.Entity<WatchListItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).HasMaxLength(255).IsRequired();
                entity.Property(e => e.MediaType).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Genre).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

                // Foreign key relationship
                entity.HasOne(e => e.User)
                      .WithMany(u => u.WatchListItems)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ShowDetail entity configuration
            modelBuilder.Entity<ShowDetail>(entity =>
            {
                entity.HasKey(e => e.Id);

                // One-to-one relationship with WatchListItem
                entity.HasOne(e => e.WatchListItem)
                      .WithOne(m => m.ShowDetail)
                      .HasForeignKey<ShowDetail>(e => e.WatchListItemId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
