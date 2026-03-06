using Microsoft.AspNetCore.Mvc;
using lab1.Services;
using lab1.DTOs;

namespace lab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValeraController : ControllerBase
    {
        private readonly IValeraService _valeraService;

        public ValeraController(IValeraService valeraService)
        {
            _valeraService = valeraService;
        }

        /// <summary>
        /// Получить всех Валер
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ValeraDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ValeraDto>>> GetAllValeras()
        {
            var valeras = await _valeraService.GetAllValerasAsync();
            return Ok(valeras);
        }

        /// <summary>
        /// Получить Валеру по ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ValeraDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ValeraDto>> GetValeraById(int id)
        {
            var valera = await _valeraService.GetValeraByIdAsync(id);
            if (valera == null)
                return NotFound($"Валера с ID {id} не найден");

            return Ok(valera);
        }

        /// <summary>
        /// Создать нового Валеру
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ValeraDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ValeraDto>> CreateValera([FromBody] CreateValeraDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var valera = await _valeraService.CreateValeraAsync(createDto);
            return CreatedAtAction(nameof(GetValeraById), new { id = valera.Id }, valera);
        }

        /// <summary>
        /// Обновить параметры Валеры
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ValeraDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ValeraDto>> UpdateValera(int id, [FromBody] UpdateValeraDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var valera = await _valeraService.UpdateValeraAsync(id, updateDto);
            if (valera == null)
                return NotFound($"Валера с ID {id} не найден");

            return Ok(valera);
        }

        /// <summary>
        /// Удалить Валеру
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteValera(int id)
        {
            var result = await _valeraService.DeleteValeraAsync(id);
            if (!result)
                return NotFound($"Валера с ID {id} не найден");

            return NoContent();
        }

        /// <summary>
        /// Выполнить действие над Валерой
        /// </summary>
        /// <param name="id">ID Валеры</param>
        /// <param name="action">Действие: work, grass, drinkandwatch, bar, marg, sing, sleep</param>
        [HttpPost("{id}/action/{action}")]
        [ProducesResponseType(typeof(ActionResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActionResultDto>> PerformAction(int id, string action)
        {
            var result = await _valeraService.PerformActionAsync(id, action);
            if (result.Valera == null)
                return NotFound($"Валера с ID {id} не найден");

            return Ok(result);
        }

        /// <summary>
        /// Сбросить параметры Валеры до начальных
        /// </summary>
        [HttpPost("{id}/reset")]
        [ProducesResponseType(typeof(ValeraDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ValeraDto>> ResetValera(int id)
        {
            var updateDto = new UpdateValeraDto
            {
                Health = 100,
                Mana = 0,
                Joy = 0,
                Fatigue = 0,
                Cash = 0
            };

            var valera = await _valeraService.UpdateValeraAsync(id, updateDto);
            if (valera == null)
                return NotFound($"Валера с ID {id} не найден");

            return Ok(valera);
        }
    }
}