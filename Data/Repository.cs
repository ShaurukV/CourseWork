using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Data;

public class Repository<T>(AppDbContext context) : IRepository<T>
    where T : class
{
    protected readonly AppDbContext Context = context;
    protected readonly DbSet<T> DbSet = context.Set<T>();

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Для получения по ID нужен метод FindAsync, который есть у DbSet
        return await DbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // Просто возвращаем все записи из таблицы
        return await DbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        // Помечаем сущность как измененную
        DbSet.Update(entity);
        await Context.SaveChangesAsync(cancellationToken);
    }

    public virtual async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        DbSet.Remove(entity);
        await Context.SaveChangesAsync(cancellationToken);
    }

    // Дополнительные полезные методы (опционально)

    public virtual IQueryable<T> GetQueryable()
    {
        return DbSet.AsQueryable();
    }

    public virtual async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        return entity != null;
    }

    public virtual async Task DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            await DeleteAsync(entity, cancellationToken);
        }
    }

    public virtual async Task<IReadOnlyList<T>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        // Создаем коллекцию объектов для FindAsync
        var idObjects = ids.Select(id => (object)id).ToArray();
        var results = new List<T>();

        foreach (var id in ids)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                results.Add(entity);
            }
        }

        return results;
    }
}