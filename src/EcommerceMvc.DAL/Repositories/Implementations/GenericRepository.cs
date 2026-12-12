using EcommerceMvc.DAL.Data;
using EcommerceMvc.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMvc.DAL.Repositories.Implementations;

public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext Context = context;
    protected DbSet<T> Set => Context.Set<T>();

    public virtual async Task<IReadOnlyList<T>> GetAllAsync() => await Set.AsNoTracking().ToListAsync();

    // Not FindAsync: Find ignores global query filters, which would expose soft-deleted rows.
    public async Task<T?> GetByIdAsync(int id)
        => await Set.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);
}
