using DomainModel;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Data;

public class PublishersRepository(AppDbContext context) : Repository<Publisher>(context), IPublishersRepository
{
    // Базовые запросы всегда включают связанные издания
    private IQueryable<Publisher> GetFullQuery()
    {
        return DbSet
            .Include(p => p.PrintedEditions)
            .AsNoTracking();
    }

    public override async Task<Publisher?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public override async Task<IReadOnlyList<Publisher>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .ToListAsync(cancellationToken);
    }

    // Поиск по имени издателя
    public async Task<IReadOnlyList<Publisher>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .Where(p => p.Name.Contains(name))
            .ToListAsync(cancellationToken);
    }

    // Поиск по email
    public async Task<IReadOnlyList<Publisher>> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .Where(p => p.Email != null && p.Email.Contains(email))
            .ToListAsync(cancellationToken);
    }

    // Универсальный поиск
    public async Task<IReadOnlyList<Publisher>> SearchAsync(
        string? nameContains = null,
        string? emailContains = null,
        bool? hasEditions = null,
        CancellationToken cancellationToken = default)
    {
        var query = GetFullQuery();

        if (!string.IsNullOrWhiteSpace(nameContains))
            query = query.Where(p => p.Name.Contains(nameContains));

        if (!string.IsNullOrWhiteSpace(emailContains))
            query = query.Where(p => p.Email != null && p.Email.Contains(emailContains));

        if (hasEditions.HasValue)
        {
            if (hasEditions.Value)
                query = query.Where(p => p.PrintedEditions.Any());
            else
                query = query.Where(p => !p.PrintedEditions.Any());
        }

        return await query.ToListAsync(cancellationToken);
    }

    // Получение издателей с количеством изданий
    public async Task<IReadOnlyList<Publisher>> GetWithEditionCountAsync(
        CancellationToken cancellationToken = default)
    {
        var publishers = await GetFullQuery()
            .ToListAsync(cancellationToken);

        // В клиентской памяти считаем количество
        foreach (var publisher in publishers)
        {
            publisher.PrintedEditions.Count(); // Загружаем коллекцию
        }

        return publishers;
    }

    // Получение издателей, отсортированных по количеству изданий
    public async Task<IReadOnlyList<Publisher>> GetSortedByEditionCountAsync(
        bool ascending = true,
        CancellationToken cancellationToken = default)
    {
        var publishers = await GetFullQuery()
            .ToListAsync(cancellationToken);

        return ascending
            ? publishers.OrderBy(p => p.PrintedEditions.Count).ToList()
            : publishers.OrderByDescending(p => p.PrintedEditions.Count).ToList();
    }

    // Получение издателей, у которых есть издания определенного типа
    public async Task<IReadOnlyList<Publisher>> GetPublishersWithEditionTypeAsync(
        EditionType editionType,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .Where(p => p.PrintedEditions.Any(pe => pe.EditionType == editionType))
            .ToListAsync(cancellationToken);
    }

    // Проверка существования издателя по имени
    public async Task<bool> ExistsByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(p => p.Name == name, cancellationToken);
    }

    // Проверка существования издателя по email
    public async Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(p => p.Email == email, cancellationToken);
    }

    // Получение издателя по точному имени
    public async Task<Publisher?> GetByExactNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
    }

    // Получение издателя по точному email
    public async Task<Publisher?> GetByExactEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .FirstOrDefaultAsync(p => p.Email == email, cancellationToken);
    }
}