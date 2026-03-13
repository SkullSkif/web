using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using lab1.Models;

namespace lab1.Data
{
    public class AppDbContext : IdentityDbContext<User, Role, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Valera> Valeras { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // ВАЖНО: это должно быть ПЕРВЫМ!

            // Настройка связи между Valera и User
            modelBuilder.Entity<Valera>()
                .HasOne(v => v.User)
                .WithMany(u => u.Valeras)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Настройка ограничений для Valera
            modelBuilder.Entity<Valera>(entity =>
            {
                entity.Property(e => e.Health).HasDefaultValue(100);
                entity.Property(e => e.Mana).HasDefaultValue(0);
                entity.Property(e => e.Joy).HasDefaultValue(0);
                entity.Property(e => e.Fatigue).HasDefaultValue(0);
                entity.Property(e => e.Cash).HasDefaultValue(0);
            });
        }
    }
}