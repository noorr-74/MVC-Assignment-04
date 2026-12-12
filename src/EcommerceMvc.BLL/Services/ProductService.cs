using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.BLL.Models;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;

namespace EcommerceMvc.BLL.Services;

public class ProductService(IUnitOfWork uow) : IProductService
{
    public async Task<PaginatedList<Product>> GetPagedAsync(ProductQuery query)
    {
        var (items, total) = await uow.Products.GetPagedAsync(query);
        return new PaginatedList<Product>(items, total, Math.Max(query.Page, 1), Math.Clamp(query.PageSize, 1, 100));
    }

    public async Task<Product?> GetByIdAsync(int id) => await uow.Products.GetByIdAsync(id);

    public async Task<Product?> GetWithCategoryAsync(int id) => await uow.Products.GetWithCategoryAsync(id);

    public async Task<Result<Product>> CreateAsync(Product product)
    {
        if (await uow.Categories.GetByIdAsync(product.CategoryId) is null)
            return Result<Product>.Fail(ErrorKind.Validation, "The chosen category does not exist.", nameof(Product.CategoryId));

        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsync();
        return Result<Product>.Success(product);
    }

    public async Task<Result> UpdateAsync(Product changes)
    {
        var product = await uow.Products.GetByIdAsync(changes.Id);
        if (product is null) return Result.Fail(ErrorKind.NotFound, "The product no longer exists.");

        if (await uow.Categories.GetByIdAsync(changes.CategoryId) is null)
            return Result.Fail(ErrorKind.Validation, "The chosen category does not exist.", nameof(Product.CategoryId));

        product.Name = changes.Name;
        product.Description = changes.Description;
        product.Price = changes.Price;
        product.CategoryId = changes.CategoryId;
        product.ImagePath = changes.ImagePath;

        await uow.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var product = await uow.Products.GetByIdAsync(id);
        if (product is null) return Result.Fail(ErrorKind.NotFound, "The product no longer exists.");

        uow.Products.Remove(product); // soft delete, see AppDbContext
        await uow.SaveChangesAsync();
        return Result.Success();
    }
}
