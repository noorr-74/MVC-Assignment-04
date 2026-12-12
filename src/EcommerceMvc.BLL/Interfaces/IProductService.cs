using EcommerceMvc.BLL.Models;
using EcommerceMvc.DAL.Models;

namespace EcommerceMvc.BLL.Interfaces;

public interface IProductService
{
    Task<PaginatedList<Product>> GetPagedAsync(ProductQuery query);
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetWithCategoryAsync(int id);
    Task<Result<Product>> CreateAsync(Product product);
    Task<Result> UpdateAsync(Product product);
    Task<Result> DeleteAsync(int id);
}
