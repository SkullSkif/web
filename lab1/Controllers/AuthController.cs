using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

        public AuthController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        // POST: api/auth/register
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

                // Хэширование пароля (Identity делает это автоматически)
                var result = await _userManager.CreateAsync(user, registerDto.Password);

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
                    Email = user.Email!,
                    Username = user.UserName!,
                    Role = role,
                    UserId = user.Id,
                    Expiration = DateTime.Now.AddDays(7)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
                // Поиск пользователя по email
                var user = await _userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                {
                    return Unauthorized(new { message = "Неверный email или пароль" });
                }

                // Проверка пароля
                var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

                if (!result.Succeeded)
                {
                    return Unauthorized(new { message = "Неверный email или пароль" });
                }

                // Получение роли
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "User";

                // Создание токена
                var token = _tokenService.CreateToken(user, role);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    Email = user.Email!,
                    Username = user.UserName!,
                    Role = role,
                    UserId = user.Id,
                    Expiration = DateTime.Now.AddDays(7)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }
    }
}