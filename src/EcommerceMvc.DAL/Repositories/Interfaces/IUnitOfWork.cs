namespace EcommerceMvc.DAL.Repositories.Interfaces;

/// <summary>Groups the repositories so one SaveChanges commits everything done in a request.</summary>
public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    Task<int> SaveChangesAsync();
}
