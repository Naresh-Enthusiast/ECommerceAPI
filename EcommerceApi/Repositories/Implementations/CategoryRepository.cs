using EcommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using EcommerceApi.Models;
using EcommerceApi.Repositories.Interfaces;
namespace EcommerceApi.Repositories.Implementations
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly EcommerceDbContext _context;
        public CategoryRepository(EcommerceDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Models.Category>> GetAllAsync()
        {
            return await _context.Categories.Include(c => c.Products).ToListAsync();
        }   
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }
    }
}
