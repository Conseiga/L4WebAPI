using L4WebAPI.Data;
using L4WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace L4WebAPI.Repositories
{
    public class ProductRepository : Repository<Product>, IRepository<Product>
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<List<Product>> GetAllAsync()
        {
            return await _dbSet.Include(p => p.Category).ToListAsync();
        }

        public new async Task<Product?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
