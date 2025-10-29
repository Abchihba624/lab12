using SimpleEfCors.Models;

namespace SimpleEfCors.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Если есть данные — ничего не делаем
            if (context.Products.Any()) return;

            var initialProducts = new[]
            {
                new Product { Name = "Карандаш", Description = "Графитовый карандаш HB", Price = 0.50m },
                new Product { Name = "Тетрадь", Description = "Линованная, 48 листов", Price = 1.20m },
                new Product { Name = "Ручка", Description = "Шариковая синяя", Price = 0.80m }
            };

            context.Products.AddRange(initialProducts);
            context.SaveChanges();
        }
    }
}
