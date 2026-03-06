using lab1.Models;

namespace lab1.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // Проверяем, есть ли уже данные
            if (context.Valeras.Any())
            {
                return; // Данные уже есть
            }

            var valeras = new Valera[]
            {
                new Valera(100, 0, 0, 0, 0),
                new Valera(80, 30, 5, 20, 100),
                new Valera(50, 70, -3, 80, 50)
            };

            foreach (var valera in valeras)
            {
                context.Valeras.Add(valera);
            }

            context.SaveChanges();
        }
    }
}