
namespace DomainModel
{
    /// <summary>
    /// Тип печатного издания
    /// </summary>
    public enum EditionType
    {
        Book,       // Книга
        Magazine,   // Журнал
        Newspaper   // Газета
    }

    /// <summary>
    /// Печатное издание
    /// </summary>
    public class PrintedEdition
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public EditionType EditionType { get; set; } = EditionType.Book;
        public string? Author { get; set; }
        public decimal Price { get; set; }

        // Связь только с издателем (без склада)
        public int? PublisherId { get; set; }
        public virtual Publisher? Publisher { get; set; }

        public override string ToString()
        {
            return $"{Title} - {Price:C}";
        }
    }
}