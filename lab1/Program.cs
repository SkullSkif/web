using Microsoft.EntityFrameworkCore;
using lab1.Data;
using lab1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "Valera API", 
        Version = "v1",
        Description = "API для управления маргиналом Валерой"
    });
});

// 👇 ДОБАВЛЯЕМ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000") // Разрешаем фронтенд
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Разрешаем куки и авторизацию
        });
});

// Настройка базы данных (используем SQLite для простоты)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=valera.db"));

// Регистрация сервисов
builder.Services.AddScoped<IValeraService, ValeraService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Valera API V1");
        c.RoutePrefix = string.Empty; // Открывает Swagger при запуске
    });
}

// 👇 ВАЖНЫЙ ПОРЯДОК: CORS должен быть до HttpsRedirection и Authorization
app.UseCors("AllowReactApp");

// app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Создание базы данных при первом запуске
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
    DbInitializer.Initialize(dbContext);
}

app.Run();