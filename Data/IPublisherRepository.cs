using DomainModel;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Data
{
    public interface IPublishersRepository : IRepository<Publisher>
    {
        // Поиск по имени
        Task<IReadOnlyList<Publisher>> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default);

        // Поиск по email
        Task<IReadOnlyList<Publisher>> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        // Универсальный поиск
        Task<IReadOnlyList<Publisher>> SearchAsync(
            string? nameContains = null,
            string? emailContains = null,
            bool? hasEditions = null,
            CancellationToken cancellationToken = default);

        // Получение с количеством изданий
        Task<IReadOnlyList<Publisher>> GetWithEditionCountAsync(
            CancellationToken cancellationToken = default);

        // Сортировка по количеству изданий
        Task<IReadOnlyList<Publisher>> GetSortedByEditionCountAsync(
            bool ascending = true,
            CancellationToken cancellationToken = default);

        // Издатели с изданиями определенного типа
        Task<IReadOnlyList<Publisher>> GetPublishersWithEditionTypeAsync(
            EditionType editionType,
            CancellationToken cancellationToken = default);

        // Проверки существования
        Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        // Получение по точным значениям
        Task<Publisher?> GetByExactNameAsync(
            string name,
            CancellationToken cancellationToken = default);

        Task<Publisher?> GetByExactEmailAsync(
            string email,
            CancellationToken cancellationToken = default);
    }
}