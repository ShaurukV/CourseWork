using DomainModel;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Data
{
    public interface IPrintedEditionsRepository : IRepository<PrintedEdition>
    {
        // Получение изданий по ID издателя
        Task<IReadOnlyList<PrintedEdition>> GetByPublisherIdAsync(
            int publisherId,
            CancellationToken cancellationToken = default);

        // Получение изданий по типу
        Task<IReadOnlyList<PrintedEdition>> GetByEditionTypeAsync(
            EditionType editionType,
            CancellationToken cancellationToken = default);

        // Поиск изданий по автору (части имени)
        Task<IReadOnlyList<PrintedEdition>> GetByAuthorAsync(
            string author,
            CancellationToken cancellationToken = default);

        // Поиск изданий по названию (части названия)
        Task<IReadOnlyList<PrintedEdition>> SearchByTitleAsync(
            string title,
            CancellationToken cancellationToken = default);

        // Фильтрация изданий по нескольким параметрам
        Task<IReadOnlyList<PrintedEdition>> GetWithFiltersAsync(
            int? publisherId = null,
            EditionType? editionType = null,
            string? titleContains = null,
            string? authorContains = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            CancellationToken cancellationToken = default);

        // Получение изданий по диапазону цен
        Task<IReadOnlyList<PrintedEdition>> GetByPriceRangeAsync(
            decimal minPrice,
            decimal maxPrice,
            CancellationToken cancellationToken = default);

        // Пагинация
        Task<(IReadOnlyList<PrintedEdition> Editions, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        // Статистика по типам изданий
        Task<Dictionary<EditionType, int>> GetEditionTypeStatisticsAsync(
            CancellationToken cancellationToken = default);

        // Сортировка по цене
        Task<IReadOnlyList<PrintedEdition>> GetSortedByPriceAsync(
            bool ascending = true,
            CancellationToken cancellationToken = default);

        // Самые дорогие издания
        Task<IReadOnlyList<PrintedEdition>> GetMostExpensiveAsync(
            int count = 10,
            CancellationToken cancellationToken = default);

        // Самые дешевые издания
        Task<IReadOnlyList<PrintedEdition>> GetCheapestAsync(
            int count = 10,
            CancellationToken cancellationToken = default);

        // Группировка по издателям
        Task<Dictionary<Publisher, List<PrintedEdition>>> GetGroupedByPublisherAsync(
            CancellationToken cancellationToken = default);

        // Уникальные авторы
        Task<IReadOnlyList<string>> GetUniqueAuthorsAsync(
            CancellationToken cancellationToken = default);

        // Издания конкретного автора (точное совпадение)
        Task<IReadOnlyList<PrintedEdition>> GetByExactAuthorAsync(
            string author,
            CancellationToken cancellationToken = default);

        // Поиск по ISBN (заглушка, если будет добавлено свойство)
        Task<IReadOnlyList<PrintedEdition>> SearchByIsbnAsync(
            string isbnPart,
            CancellationToken cancellationToken = default);
    }
}