using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using lab1.Services;
using lab1.DTOs;

namespace lab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Все методы требуют авторизации, кроме регистрации и входа
    public class ValeraController : ControllerBase
    {
        private readonly IValeraService _valeraService;

        public ValeraController(IValeraService valeraService)
        {
            _valeraService = valeraService;
        }

private int GetCurrentUserId()
{
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    Console.WriteLine($"GetCurrentUserId - Claim found: {userIdClaim}");
    
    if (int.TryParse(userIdClaim, out int userId))
    {
        Console.WriteLine($"GetCurrentUserId - Parsed userId: {userId}");
        return userId;
    }
    
    Console.WriteLine("GetCurrentUserId - Failed to parse userId");
    return 0;
}

        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // GET: api/valera - Только для администратора
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<ValeraDto>>> GetAllValeras()
        {
            var valeras = await _valeraService.GetAllValerasAsync();
            return Ok(valeras);
        }

        // GET: api/valera/my - Для обычного пользователя (только свои)
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<ValeraDto>>> GetMyValeras()
        {
            var userId = GetCurrentUserId();
            var valeras = await _valeraService.GetMyValerasAsync(userId);
            return Ok(valeras);
        }

        // GET: api/valera/5 - Доступ с проверкой прав
        [HttpGet("{id}")]
        public async Task<ActionResult<ValeraDto>> GetValeraById(int id)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();
            
            var valera = await _valeraService.GetValeraByIdAsync(id, userId, isAdmin);
            if (valera == null)
                return NotFound($"Валера с ID {id} не найден или у вас нет прав");

            return Ok(valera);
        }

        // POST: api/valera - Создание (доступно всем авторизованным)
[HttpPost]
public async Task<ActionResult<ValeraDto>> CreateValera([FromBody] CreateValeraDto createDto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var userId = GetCurrentUserId();
    Console.WriteLine($"CreateValera - UserId из токена: {userId}");
    
    if (userId == 0)
    {
        return Unauthorized("Не удалось определить пользователя");
    }

    var valera = await _valeraService.CreateValeraAsync(createDto, userId);
    
    return CreatedAtAction(nameof(GetValeraById), new { id = valera.Id }, valera);
}

        // PUT: api/valera/5 - Обновление с проверкой прав
        [HttpPut("{id}")]
        public async Task<ActionResult<ValeraDto>> UpdateValera(int id, [FromBody] UpdateValeraDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();
            
            var valera = await _valeraService.UpdateValeraAsync(id, updateDto, userId, isAdmin);
            if (valera == null)
                return NotFound($"Валера с ID {id} не найден или у вас нет прав");

            return Ok(valera);
        }

        // DELETE: api/valera/5 - Удаление с проверкой прав
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteValera(int id)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();
            
            var result = await _valeraService.DeleteValeraAsync(id, userId, isAdmin);
            if (!result)
                return NotFound($"Валера с ID {id} не найден или у вас нет прав");

            return NoContent();
        }

        // POST: api/valera/5/action/work - Действие с проверкой прав
[HttpPost("{id}/action/{action}")]
public async Task<ActionResult<ActionResultDto>> PerformAction(int id, string action)
{
    var userId = GetCurrentUserId();
    var isAdmin = IsAdmin();
    
    var result = await _valeraService.PerformActionAsync(id, action, userId, isAdmin);
    if (result.Valera == null)
    {
        if (result.Message.Contains("не найден"))
            return NotFound(result);
        return Forbid();
    }

    return Ok(result);
}

        // POST: api/valera/5/reset - Сброс с проверкой прав
        [HttpPost("{id}/reset")]
        public async Task<ActionResult<ValeraDto>> ResetValera(int id)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();
            
            var valera = await _valeraService.ResetValeraAsync(id, userId, isAdmin);
            if (valera == null)
                return NotFound($"Валера с ID {id} не найден или у вас нет прав");

            return Ok(valera);
        }
    }
}