namespace SimpleEfCors.Models
{
    public class Product
    {
        // Первичный ключ (EF поймёт это автоматически)
        public int Id { get; set; }

        // Название товара
        public string Name { get; set; } = null!;

        // Краткое описание (необязательно)
        public string? Description { get; set; }

        // Цена
        public decimal Price { get; set; }
    }
}
