using lab1.Models;
using lab1.DTOs;

namespace lab1.Services
{
    public interface IValeraService
    {
        // Для администратора - все Валеры
        Task<IEnumerable<ValeraDto>> GetAllValerasAsync();
        
        // Для обычного пользователя - только свои
        Task<IEnumerable<ValeraDto>> GetMyValerasAsync(int userId);
        
        Task<ValeraDto> GetValeraByIdAsync(int id, int userId, bool isAdmin);
        Task<ValeraDto> CreateValeraAsync(CreateValeraDto createDto, int userId);
        Task<ValeraDto> UpdateValeraAsync(int id, UpdateValeraDto updateDto, int userId, bool isAdmin);
        Task<bool> DeleteValeraAsync(int id, int userId, bool isAdmin);
        Task<ActionResultDto> PerformActionAsync(int id, string action, int userId, bool isAdmin);
        Task<ValeraDto> ResetValeraAsync(int id, int userId, bool isAdmin);
    }
}