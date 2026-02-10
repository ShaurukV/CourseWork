using DomainModel;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Data;

public class WarehouseItemsRepository(AppDbContext context) : Repository<WarehouseItem>(context), IWarehouseItemsRepository
{
    // Базовые запросы всегда включают связанные данные
    private IQueryable<WarehouseItem> GetFullQuery()
    {
        return DbSet
            .Include(wi => wi.PrintedEdition)
            .ThenInclude(pe => pe.Publisher)
            .AsNoTracking();
    }

    public override async Task<WarehouseItem?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .FirstOrDefaultAsync(wi => wi.Id == id, cancellationToken);
    }

    public override async Task<IReadOnlyList<WarehouseItem>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .ToListAsync(cancellationToken);
    }

    // Основные методы поиска
    public async Task<IReadOnlyList<WarehouseItem>> GetByPrintedEditionIdAsync(
        int printedEditionId,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .Where(wi => wi.PrintedEditionId == printedEditionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WarehouseItem>> GetLowStockItemsAsync(
        int threshold = 10,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .Where(wi => wi.CurrentQuantity <= threshold)
            .OrderBy(wi => wi.CurrentQuantity)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WarehouseItem>> GetByEditionTypeAsync(
        EditionType editionType,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .Where(wi => wi.PrintedEdition.EditionType == editionType)
            .ToListAsync(cancellationToken);
    }

    // Основной метод фильтрации
    public async Task<IReadOnlyList<WarehouseItem>> SearchAsync(
        int? printedEditionId = null,
        int? publisherId = null,
        EditionType? editionType = null,
        int? minQuantity = null,
        int? maxQuantity = null,
        CancellationToken cancellationToken = default)
    {
        var query = GetFullQuery();

        if (printedEditionId.HasValue)
            query = query.Where(wi => wi.PrintedEditionId == printedEditionId.Value);

        if (publisherId.HasValue)
            query = query.Where(wi => wi.PrintedEdition.PublisherId == publisherId.Value);

        if (editionType.HasValue)
            query = query.Where(wi => wi.PrintedEdition.EditionType == editionType.Value);

        if (minQuantity.HasValue)
            query = query.Where(wi => wi.CurrentQuantity >= minQuantity.Value);

        if (maxQuantity.HasValue)
            query = query.Where(wi => wi.CurrentQuantity <= maxQuantity.Value);

        return await query.ToListAsync(cancellationToken);
    }

    // Методы управления количеством
    public async Task<bool> UpdateQuantityAsync(
        int warehouseItemId,
        int newQuantity,
        CancellationToken cancellationToken = default)
    {
        var item = await DbSet.FindAsync(new object[] { warehouseItemId }, cancellationToken);
        if (item == null) return false;

        item.CurrentQuantity = newQuantity;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AddQuantityAsync(
        int warehouseItemId,
        int amount,
        CancellationToken cancellationToken = default)
    {
        var item = await DbSet.FindAsync(new object[] { warehouseItemId }, cancellationToken);
        if (item == null) return false;

        item.CurrentQuantity += amount;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoveQuantityAsync(
        int warehouseItemId,
        int amount,
        CancellationToken cancellationToken = default)
    {
        var item = await DbSet.FindAsync(new object[] { warehouseItemId }, cancellationToken);
        if (item == null || item.CurrentQuantity < amount) return false;

        item.CurrentQuantity -= amount;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Проверка существования
    public async Task<bool> ExistsForPrintedEditionAsync(
        int printedEditionId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(wi => wi.PrintedEditionId == printedEditionId, cancellationToken);
    }

    // Получение позиции по изданию
    public async Task<WarehouseItem?> GetByPrintedEditionAsync(
        int printedEditionId,
        CancellationToken cancellationToken = default)
    {
        return await GetFullQuery()
            .FirstOrDefaultAsync(wi => wi.PrintedEditionId == printedEditionId, cancellationToken);
    }
}