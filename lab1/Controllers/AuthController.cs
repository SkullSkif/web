using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lab1.Data;
using lab1.DTOs;
using lab1.Models;
using lab1.Services;

namespace lab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly AppDbContext _context;

        public AuthController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenService tokenService,
            AppDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            try
            {
                // Проверка уникальности email
                var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "Пользователь с таким email уже существует" });
                }

                // Создание пользователя
                var user = new User
                {
                    UserName = registerDto.Username,
                    Email = registerDto.Email
                };

                var result = await _userManager.CreateAsync(user, registerDto.Password);

                // Исправлено: IdentityResult.Success - это статическое свойство, но мы проверяем result.Succeeded
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Ошибка при создании пользователя: {errors}" });
                }

                // Добавление роли по умолчанию
                await _userManager.AddToRoleAsync(user, "User");

                // Получение роли
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "User";

                // Создание токена
                var token = _tokenService.CreateToken(user, role);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    Email = user.Email ?? "",
                    Username = user.UserName ?? "",
                    Role = role,
                    UserId = user.Id,
                    Expiration = DateTime.Now.AddDays(7)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера", error = ex.Message });
            }
        }

[HttpPost("login")]
public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
{
    try
    {
        Console.WriteLine($"========== ПОПЫТКА ВХОДА ==========");
        Console.WriteLine($"Email: {loginDto.Email}");
        Console.WriteLine($"Время: {DateTime.Now}");
        
        // Поиск пользователя по email
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            Console.WriteLine($"Пользователь с email {loginDto.Email} не найден");
            return Unauthorized(new { message = "Неверный email или пароль" });
        }

        Console.WriteLine($"Пользователь найден: Id={user.Id}, UserName={user.UserName}");

        // Проверка пароля
        Console.WriteLine("Проверка пароля...");
        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        Console.WriteLine($"Результат проверки пароля: Succeeded={result.Succeeded}");

        if (!result.Succeeded)
        {
            Console.WriteLine("Неверный пароль");
            return Unauthorized(new { message = "Неверный email или пароль" });
        }

        // Получение роли
        Console.WriteLine("Получение ролей пользователя...");
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";
        Console.WriteLine($"Роль пользователя: {role}");

        // Создание токена
        Console.WriteLine("Создание JWT токена...");
        var token = _tokenService.CreateToken(user, role);
        Console.WriteLine($"Токен создан успешно");

        var response = new AuthResponseDto
        {
            Token = token,
            Email = user.Email ?? "",
            Username = user.UserName ?? "",
            Role = role,
            UserId = user.Id,
            Expiration = DateTime.Now.AddDays(7)
        };

        Console.WriteLine($"========== ВХОД УСПЕШЕН ==========");
        return Ok(response);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"!!!!!!!!!! ОШИБКА ВХОДА !!!!!!!!!!");
        Console.WriteLine($"Тип ошибки: {ex.GetType().Name}");
        Console.WriteLine($"Сообщение: {ex.Message}");
        Console.WriteLine($"Stack Trace: {ex.StackTrace}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
        }
        
        return StatusCode(500, new { message = "Внутренняя ошибка сервера", error = ex.Message });
    }
}

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            var users = await _userManager.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Email = u.Email ?? "",
                    UserName = u.UserName ?? ""
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}