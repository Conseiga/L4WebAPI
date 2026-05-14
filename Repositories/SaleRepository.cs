using L4WebAPI.Data;
using L4WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace L4WebAPI.Repositories
{
    public class SaleRepository : Repository<Sale>, IRepository<Sale>
    {
        public SaleRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<List<Sale>> GetAllAsync()
        {
            return await _dbSet
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .ToListAsync();
        }

        public new async Task<Sale?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
