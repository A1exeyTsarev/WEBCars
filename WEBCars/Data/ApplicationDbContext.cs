using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using WEBCars.Models;

namespace WEBCars.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<BodyType> BodyTypes { get; set; } // ← должно быть BodyType, а не Tag

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Добавляем начальные типы кузова
            modelBuilder.Entity<BodyType>().HasData(
                new BodyType { Id = 1, Name = "Седан" },
                new BodyType { Id = 2, Name = "Универсал" },
                new BodyType { Id = 3, Name = "Внедорожник" },
                new BodyType { Id = 4, Name = "Купе" },
                new BodyType { Id = 5, Name = "Хэтчбек" }
            );
        }
    }
}