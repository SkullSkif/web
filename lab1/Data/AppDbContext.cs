using Microsoft.EntityFrameworkCore;
using lab1.Models;

namespace lab1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Valera> Valeras { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка ограничений для полей Valera
            modelBuilder.Entity<Valera>(entity =>
            {
                entity.Property(e => e.Health)
                    .HasDefaultValue(100)
                    .HasMaxLength(100);

                entity.Property(e => e.Mana)
                    .HasDefaultValue(0)
                    .HasMaxLength(100);

                entity.Property(e => e.Joy)
                    .HasDefaultValue(0)
                    .HasMaxLength(20);

                entity.Property(e => e.Fatigue)
                    .HasDefaultValue(0)
                    .HasMaxLength(100);

                entity.Property(e => e.Cash)
                    .HasDefaultValue(0);
            });
        }
    }
}