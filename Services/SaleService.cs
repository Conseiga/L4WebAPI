using L4WebAPI.DTOs;
using L4WebAPI.Models;
using L4WebAPI.Repositories;

namespace L4WebAPI.Services
{
    public class SaleService : ISaleService
    {
        private readonly IRepository<Sale> _saleRepository;
        private readonly IRepository<SaleItem> _saleItemRepository;

        public SaleService(IRepository<Sale> saleRepository, IRepository<SaleItem> saleItemRepository)
        {
            _saleRepository = saleRepository;
            _saleItemRepository = saleItemRepository;
        }

        public async Task<List<SaleDto>> GetAllAsync()
        {
            var sales = await _saleRepository.GetAllAsync();
            return sales.Select(s => MapToDto(s)).ToList();
        }

        public async Task<SaleDto?> GetByIdAsync(int id)
        {
            var sale = await _saleRepository.GetByIdAsync(id);
            return sale == null ? null : MapToDto(sale);
        }

        public async Task<SaleDto> CreateAsync(SaleCreateDto dto)
        {
            var sale = new Sale
            {
                Date = dto.Date,
                SaleItems = dto.Items.Select(item => new SaleItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                }).ToList()
            };

            await _saleRepository.AddAsync(sale);
            await _saleRepository.SaveAsync();

            // Recharger la vente avec les relations
            var createdSale = await _saleRepository.GetByIdAsync(sale.Id);
            return MapToDto(createdSale!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sale = await _saleRepository.GetByIdAsync(id);
            if (sale == null) return false;

            _saleRepository.Delete(sale);
            await _saleRepository.SaveAsync();

            return true;
        }

        private static SaleDto MapToDto(Sale sale)
        {
            var items = sale.SaleItems?.Select(si => new SaleItemDto
            {
                SaleId = si.SaleId,
                ProductId = si.ProductId,
                ProductName = si.Product?.Name ?? string.Empty,
                Quantity = si.Quantity,
                SalePrice = si.SalePrice,
                SubTotal = si.Quantity * si.SalePrice
            }).ToList() ?? new List<SaleItemDto>();

            return new SaleDto
            {
                Id = sale.Id,
                Date = sale.Date,
                Items = items,
                TotalAmount = items.Sum(i => i.SubTotal)
            };
        }
    }
}
