using Microsoft.EntityFrameworkCore;
using SimpleEfCors.Data;

var builder = WebApplication.CreateBuilder(args);

// 1) Добавляем DbContext с InMemory-провайдером
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("SimpleInMemoryDb"));

// 2) Настройка CORS
// Для обучения разрешим конкретный фронтенд (рекомендуется), 
// но можно изменить на builder.AllowAnyOrigin() для теста (не безопасно для прод).
var corsPolicyName = "AllowLocalhost3000";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName, policy =>
    {
        policy.WithOrigins("http://localhost:3000") // <-- сюда указываем фронтенд
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Включаем Swagger (удобно для тестирования)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Включаем CORS
app.UseCors(corsPolicyName);

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Выполняем инициализацию данных при старте
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

app.Run();
