using EcommerceMvc.DAL.Data;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMvc.DAL.Repositories.Implementations;

public class ProductRepository(AppDbContext context) : GenericRepository<Product>(context), IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllWithCategoryAsync()
        => await Set.AsNoTracking().Include(p => p.Category).OrderBy(p => p.Name).ToListAsync();

    public async Task<Product?> GetWithCategoryAsync(int id)
        => await Set.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductQuery query)
    {
        var products = Set.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            products = products.Where(p => p.Name.Contains(term) || (p.Description != null && p.Description.Contains(term)));
        }

        if (query.CategoryId is > 0)
            products = products.Where(p => p.CategoryId == query.CategoryId);

        var total = await products.CountAsync();

        // Id is the tie-breaker so paging stays stable when many rows share the same value.
        products = query.Sort switch
        {
            "name_desc" => products.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
            "price" => products.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => products.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "newest" => products.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
            _ => products.OrderBy(p => p.Name).ThenBy(p => p.Id)
        };

        var page = Math.Max(query.Page, 1);
        var size = Math.Clamp(query.PageSize, 1, 100);
        var items = await products.Skip((page - 1) * size).Take(size).ToListAsync();

        return (items, total);
    }
}
