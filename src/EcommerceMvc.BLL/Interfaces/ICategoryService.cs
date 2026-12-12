using EcommerceMvc.BLL.Models;
using EcommerceMvc.DAL.Models;

namespace EcommerceMvc.BLL.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> GetWithProductsAsync(int id);
    Task<Result<Category>> CreateAsync(string name);
    Task<Result> UpdateAsync(int id, string name);

    /// <summary>Fails with Conflict while the category still has products.</summary>
    Task<Result> DeleteAsync(int id);
}
