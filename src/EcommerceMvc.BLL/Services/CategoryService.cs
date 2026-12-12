using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.BLL.Models;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;

namespace EcommerceMvc.BLL.Services;

public class CategoryService(IUnitOfWork uow) : ICategoryService
{
    private const string DuplicateMessage = "This category already exists.";

    public async Task<IReadOnlyList<Category>> GetAllAsync() => await uow.Categories.GetAllAsync();

    public async Task<Category?> GetByIdAsync(int id) => await uow.Categories.GetByIdAsync(id);

    public async Task<Category?> GetWithProductsAsync(int id) => await uow.Categories.GetWithProductsAsync(id);

    public async Task<Result<Category>> CreateAsync(string name)
    {
        name = name.Trim();
        if (await uow.Categories.NameExistsAsync(name))
            return Result<Category>.Fail(ErrorKind.Conflict, DuplicateMessage, nameof(Category.Name));

        var category = new Category { Name = name };
        await uow.Categories.AddAsync(category);
        await uow.SaveChangesAsync();
        return Result<Category>.Success(category);
    }

    public async Task<Result> UpdateAsync(int id, string name)
    {
        name = name.Trim();

        // Load the stored row and change only what the user may edit (keeps CreatedAt etc. intact).
        var category = await uow.Categories.GetByIdAsync(id);
        if (category is null) return Result.Fail(ErrorKind.NotFound, "The category no longer exists.");

        if (await uow.Categories.NameExistsAsync(name, id))
            return Result.Fail(ErrorKind.Conflict, DuplicateMessage, nameof(Category.Name));

        category.Name = name;
        await uow.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var category = await uow.Categories.GetByIdAsync(id);
        if (category is null) return Result.Fail(ErrorKind.NotFound, "The category no longer exists.");

        if (await uow.Categories.HasProductsAsync(id))
            return Result.Fail(ErrorKind.Conflict, "Delete or move this category's products first.");

        uow.Categories.Remove(category); // soft delete, see AppDbContext
        await uow.SaveChangesAsync();
        return Result.Success();
    }
}
