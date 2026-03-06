using lab1.Models;
using lab1.DTOs;

namespace lab1.Services
{
    public interface IValeraService
    {
        Task<IEnumerable<ValeraDto>> GetAllValerasAsync();
        Task<ValeraDto> GetValeraByIdAsync(int id);
        Task<ValeraDto> CreateValeraAsync(CreateValeraDto createDto);
        Task<ValeraDto> UpdateValeraAsync(int id, UpdateValeraDto updateDto);
        Task<bool> DeleteValeraAsync(int id);
        Task<ActionResultDto> PerformActionAsync(int id, string action);
        Task<ValeraDto> ResetValeraAsync(int id);  
    }
}