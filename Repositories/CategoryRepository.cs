using L4WebAPI.Data;
using L4WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace L4WebAPI.Repositories
{
    public class CategoryRepository : Repository<Category>, IRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<List<Category>> GetAllAsync()
        {
            return await _dbSet.Include(c => c.Products).ToListAsync();
        }

        public new async Task<Category?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
