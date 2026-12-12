using EcommerceMvc.DAL.Data;
using EcommerceMvc.DAL.Repositories.Interfaces;

namespace EcommerceMvc.DAL.Repositories.Implementations;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private ICategoryRepository? _categories;
    private IProductRepository? _products;

    public ICategoryRepository Categories => _categories ??= new CategoryRepository(context);
    public IProductRepository Products => _products ??= new ProductRepository(context);

    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();

    public void Dispose() => context.Dispose();
}
