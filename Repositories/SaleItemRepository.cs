using L4WebAPI.Data;
using L4WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace L4WebAPI.Repositories
{
    public class SaleItemRepository : Repository<SaleItem>, IRepository<SaleItem>
    {
        public SaleItemRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<List<SaleItem>> GetAllAsync()
        {
            return await _dbSet
                .Include(si => si.Sale)
                .Include(si => si.Product)
                .ToListAsync();
        }

        public async Task<SaleItem?> GetByIdAsync(int saleId, int productId)
        {
            return await _dbSet
                .Include(si => si.Sale)
                .Include(si => si.Product)
                .FirstOrDefaultAsync(si => si.SaleId == saleId && si.ProductId == productId);
        }
    }
}
