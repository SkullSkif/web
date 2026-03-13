using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using lab1.Data;
using lab1.Models;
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
    
    // Добавляем поддержку JWT в Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Введите JWT токен"
    });
    
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// База данных
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=valera.db"));

// Identity
builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var signingKey = builder.Configuration["JWT:SigningKey"] ?? 
        "my-super-secret-key-for-valera-project-that-is-at-least-64-characters-long-123456";
    
    // Убеждаемся, что ключ достаточно длинный
    if (signingKey.Length < 64)
    {
        signingKey = signingKey.PadRight(64, 'x');
    }
    
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(signingKey))
    };
    
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            
            return Task.CompletedTask;
        }
    };
});

// Регистрация сервисов
builder.Services.AddScoped<IValeraService, ValeraService>();
builder.Services.AddScoped<ITokenService, TokenService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Valera API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Создание базы данных и ролей при первом запуске
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    
    Console.WriteLine("========== ИНИЦИАЛИЗАЦИЯ БАЗЫ ДАННЫХ ==========");
    
    // Применяем миграции или создаем базу данных
    dbContext.Database.EnsureCreated();
    Console.WriteLine("✓ База данных создана");
    
    // Создание ролей
    string[] roleNames = { "Admin", "User" };
    foreach (var roleName in roleNames)
    {
        var roleExist = roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult();
        if (!roleExist)
        {
            Console.WriteLine($"Создание роли: {roleName}");
            roleManager.CreateAsync(new Role { Name = roleName }).GetAwaiter().GetResult();
            Console.WriteLine($"✓ Роль {roleName} создана");
        }
        else
        {
            Console.WriteLine($"✓ Роль {roleName} уже существует");
        }
    }
    
    // Создание администратора по умолчанию
    var adminEmail = "admin@valera.com";
    var adminUser = userManager.FindByEmailAsync(adminEmail).GetAwaiter().GetResult();
    if (adminUser == null)
    {
        Console.WriteLine("Создание администратора по умолчанию...");
        adminUser = new User
        {
            UserName = "admin",
            Email = adminEmail
        };
        
        var result = userManager.CreateAsync(adminUser, "Admin123!").GetAwaiter().GetResult();
        if (result.Succeeded)
        {
            Console.WriteLine("✓ Администратор создан успешно");
            var roleResult = userManager.AddToRoleAsync(adminUser, "Admin").GetAwaiter().GetResult();
            if (roleResult.Succeeded)
            {
                Console.WriteLine("✓ Роль Admin назначена администратору");
            }
            else
            {
                Console.WriteLine("✗ Ошибка при назначении роли:");
                foreach (var error in roleResult.Errors)
                {
                    Console.WriteLine($"  - {error.Description}");
                }
            }
        }
        else
        {
            Console.WriteLine("✗ Ошибка при создании администратора:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"  - {error.Description}");
            }
        }
    }
    else
    {
        Console.WriteLine($"✓ Администратор уже существует (Id: {adminUser.Id})");
        
        // Проверяем, есть ли у администратора роль Admin
        var roles = userManager.GetRolesAsync(adminUser).GetAwaiter().GetResult();
        Console.WriteLine($"Роли администратора: {string.Join(", ", roles)}");
        
        if (!roles.Contains("Admin"))
        {
            Console.WriteLine("Добавление роли Admin существующему администратору");
            userManager.AddToRoleAsync(adminUser, "Admin").GetAwaiter().GetResult();
        }
    }
    
    // Вывод списка всех пользователей
    Console.WriteLine("\nСписок пользователей в базе:");
    var users = userManager.Users.ToList();
    foreach (var user in users)
    {
        var userRoles = userManager.GetRolesAsync(user).GetAwaiter().GetResult();
        Console.WriteLine($"- {user.UserName} ({user.Email}): Роли: {string.Join(", ", userRoles)}");
    }
    
    Console.WriteLine("================================================");
    
    DbInitializer.Initialize(dbContext);
}

app.Run();