using DomainModel;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Data;

public class PrintedEditionsRepository : Repository<PrintedEdition>, IPrintedEditionsRepository
{
    public PrintedEditionsRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetByPublisherIdAsync(
        int publisherId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.PublisherId == publisherId)
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public override async Task<PrintedEdition?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pe => pe.Publisher)
            .FirstOrDefaultAsync(pe => pe.Id == id, cancellationToken);
    }

    public override async Task<IReadOnlyList<PrintedEdition>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetByEditionTypeAsync(
        EditionType editionType,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.EditionType == editionType)
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetByAuthorAsync(
        string author,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.Author != null && pe.Author.Contains(author))
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> SearchByTitleAsync(
        string title,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.Title.Contains(title))
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetWithFiltersAsync(
        int? publisherId = null,
        EditionType? editionType = null,
        string? titleContains = null,
        string? authorContains = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsQueryable();

        if (publisherId.HasValue)
        {
            query = query.Where(pe => pe.PublisherId == publisherId.Value);
        }

        if (editionType.HasValue)
        {
            query = query.Where(pe => pe.EditionType == editionType.Value);
        }

        if (!string.IsNullOrWhiteSpace(titleContains))
        {
            query = query.Where(pe => pe.Title.Contains(titleContains));
        }

        if (!string.IsNullOrWhiteSpace(authorContains))
        {
            query = query.Where(pe => pe.Author != null && pe.Author.Contains(authorContains));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(pe => pe.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(pe => pe.Price <= maxPrice.Value);
        }

        return await query
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetByPriceRangeAsync(
        decimal minPrice,
        decimal maxPrice,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.Price >= minPrice && pe.Price <= maxPrice)
            .Include(pe => pe.Publisher)
            .OrderBy(pe => pe.Price)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<PrintedEdition> Editions, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await DbSet.CountAsync(cancellationToken);

        var editions = await DbSet
            .Include(pe => pe.Publisher)
            .OrderBy(pe => pe.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return (editions, totalCount);
    }

    public async Task<Dictionary<EditionType, int>> GetEditionTypeStatisticsAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .GroupBy(pe => pe.EditionType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetSortedByPriceAsync(
        bool ascending = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(pe => pe.Publisher)
            .AsNoTracking();

        return ascending
            ? await query.OrderBy(pe => pe.Price).ToListAsync(cancellationToken)
            : await query.OrderByDescending(pe => pe.Price).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetMostExpensiveAsync(
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pe => pe.Publisher)
            .OrderByDescending(pe => pe.Price)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetCheapestAsync(
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pe => pe.Publisher)
            .OrderBy(pe => pe.Price)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<Publisher, List<PrintedEdition>>> GetGroupedByPublisherAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await DbSet
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return result
            .GroupBy(pe => pe.Publisher)
            .Where(g => g.Key != null)
            .ToDictionary(g => g.Key!, g => g.ToList());
    }

    public async Task<IReadOnlyList<string>> GetUniqueAuthorsAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.Author != null)
            .Select(pe => pe.Author!)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> GetByExactAuthorAsync(
        string author,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(pe => pe.Author == author)
            .Include(pe => pe.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrintedEdition>> SearchByIsbnAsync(
        string isbnPart,
        CancellationToken cancellationToken = default)
    {
        // Метод-заглушка, если в будущем добавится свойство ISBN
        return await Task.FromResult<IReadOnlyList<PrintedEdition>>(new List<PrintedEdition>());
    }
}