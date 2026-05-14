using L4WebAPI.DTOs;

namespace L4WebAPI.Services
{
    public interface ISaleService
    {
        Task<List<SaleDto>> GetAllAsync();
        Task<SaleDto?> GetByIdAsync(int id);
        Task<SaleDto> CreateAsync(SaleCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
