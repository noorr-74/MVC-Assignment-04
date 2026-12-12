using EcommerceMvc.DAL.Data;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMvc.DAL.Repositories.Implementations;

public class CategoryRepository(AppDbContext context) : GenericRepository<Category>(context), ICategoryRepository
{
    public override async Task<IReadOnlyList<Category>> GetAllAsync()
        => await Set.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public async Task<Category?> GetWithProductsAsync(int id)
        => await Set.AsNoTracking().Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        => await Set.AnyAsync(c => c.Name == name && (excludeId == null || c.Id != excludeId));

    public async Task<bool> HasProductsAsync(int id)
        => await Context.Products.AnyAsync(p => p.CategoryId == id);
}
