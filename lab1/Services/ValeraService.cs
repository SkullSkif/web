using Microsoft.EntityFrameworkCore;
using lab1.Data;
using lab1.Models;
using lab1.DTOs;

namespace lab1.Services
{
    public class ValeraService : IValeraService
    {
        private readonly AppDbContext _context;

        public ValeraService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ValeraDto>> GetAllValerasAsync()
        {
            return await _context.Valeras
                .Select(v => MapToDto(v))
                .ToListAsync();
        }

        public async Task<ValeraDto> GetValeraByIdAsync(int id)
        {
            var valera = await _context.Valeras.FindAsync(id);
            return valera == null ? null : MapToDto(valera);
        }

        public async Task<ValeraDto> CreateValeraAsync(CreateValeraDto createDto)
        {
            var valera = new Valera(
                createDto.Health,
                createDto.Mana,
                createDto.Joy,
                createDto.Fatigue,
                createDto.Cash
            );

            _context.Valeras.Add(valera);
            await _context.SaveChangesAsync();

            return MapToDto(valera);
        }

        public async Task<ValeraDto> UpdateValeraAsync(int id, UpdateValeraDto updateDto)
        {
            var valera = await _context.Valeras.FindAsync(id);
            if (valera == null)
                return null;

            valera.Health = updateDto.Health;
            valera.Mana = updateDto.Mana;
            valera.Joy = updateDto.Joy;
            valera.Fatigue = updateDto.Fatigue;
            valera.Cash = updateDto.Cash;

            await _context.SaveChangesAsync();
            return MapToDto(valera);
        }

        public async Task<bool> DeleteValeraAsync(int id)
        {
            var valera = await _context.Valeras.FindAsync(id);
            if (valera == null)
                return false;

            _context.Valeras.Remove(valera);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ActionResultDto> PerformActionAsync(int id, string action)
        {
            var valera = await _context.Valeras.FindAsync(id);
            if (valera == null)
            {
                return new ActionResultDto
                {
                    Success = false,
                    Message = "Валера не найден",
                    Valera = null
                };
            }

            string message = "";
            bool success = true;

            try
            {
                switch (action.ToLower())
                {
                    case "work":
                    case "gotowork":
                        success = valera.GoToWork();
                        message = success ? "Валера сходил на работу" : "Валера не может пойти на работу (алкоголь >= 50 или усталость >= 10)";
                        break;

                    case "grass":
                    case "touchgrass":
                        valera.TouchGrass();
                        message = "Валера созерцал природу";
                        break;

                    case "drinkandwatch":
                        valera.DrinkAndWatch();
                        message = "Валера пил вино и смотрел сериал";
                        break;

                    case "bar":
                    case "gotobar":
                        valera.GoToBar();
                        message = "Валера сходил в бар";
                        break;

                    case "marg":
                    case "drinkwithmarg":
                        valera.DrinkWithMarg();
                        message = "Валера выпил с маргинальными личностями";
                        break;

                    case "sing":
                        valera.Sing();
                        message = "Валера пел в метро";
                        break;

                    case "sleep":
                        valera.Sleep();
                        message = "Валера поспал";
                        break;

                    default:
                        success = false;
                        message = "Неизвестное действие";
                        break;
                }

                await _context.SaveChangesAsync();

                return new ActionResultDto
                {
                    Success = success,
                    Message = message,
                    Valera = MapToDto(valera)
                };
            }
            catch (Exception ex)
            {
                return new ActionResultDto
                {
                    Success = false,
                    Message = $"Ошибка: {ex.Message}",
                    Valera = MapToDto(valera)
                };
            }
        }

        public async Task<ValeraDto> ResetValeraAsync(int id)
            {
                var valera = await _context.Valeras.FindAsync(id);
                if (valera == null)
                    return null;

                // Сброс к начальным значениям
                valera.Health = 100;
                valera.Mana = 0;
                valera.Joy = 0;
                valera.Fatigue = 0;
                valera.Cash = 0;

                await _context.SaveChangesAsync();
                return MapToDto(valera);
            }

        private static ValeraDto MapToDto(Valera valera)
        {
            return new ValeraDto
            {
                Id = valera.Id,
                Health = valera.Health,
                Mana = valera.Mana,
                Joy = valera.Joy,
                Fatigue = valera.Fatigue,
                Cash = valera.Cash
            };
        }
    }
}