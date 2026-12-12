using EcommerceMvc.DAL.Models;

namespace EcommerceMvc.DAL.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IReadOnlyList<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetWithCategoryAsync(int id);
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductQuery query);
}
