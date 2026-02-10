using DomainModel;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Data
{
    public interface IWarehouseItemsRepository : IRepository<WarehouseItem>
    {
        // Основные методы поиска
        Task<IReadOnlyList<WarehouseItem>> GetByPrintedEditionIdAsync(
            int printedEditionId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<WarehouseItem>> GetLowStockItemsAsync(
            int threshold = 10,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<WarehouseItem>> GetByEditionTypeAsync(
            EditionType editionType,
            CancellationToken cancellationToken = default);

        // Универсальный поиск
        Task<IReadOnlyList<WarehouseItem>> SearchAsync(
            int? printedEditionId = null,
            int? publisherId = null,
            EditionType? editionType = null,
            int? minQuantity = null,
            int? maxQuantity = null,
            CancellationToken cancellationToken = default);

        // Управление количеством
        Task<bool> UpdateQuantityAsync(
            int warehouseItemId,
            int newQuantity,
            CancellationToken cancellationToken = default);

        Task<bool> AddQuantityAsync(
            int warehouseItemId,
            int amount,
            CancellationToken cancellationToken = default);

        Task<bool> RemoveQuantityAsync(
            int warehouseItemId,
            int amount,
            CancellationToken cancellationToken = default);

        // Проверки
        Task<bool> ExistsForPrintedEditionAsync(
            int printedEditionId,
            CancellationToken cancellationToken = default);

        // Получение по изданию
        Task<WarehouseItem?> GetByPrintedEditionAsync(
            int printedEditionId,
            CancellationToken cancellationToken = default);
    }
}