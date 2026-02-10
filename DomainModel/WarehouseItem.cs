
namespace DomainModel
{
    /// <summary>
    /// Складская позиция
    /// </summary>
    public class WarehouseItem
    {
        public int Id { get; set; }
        public int CurrentQuantity { get; set; } = 0;

        // Связь с изданием (теперь связь в этом классе)
        public int PrintedEditionId { get; set; }
        public virtual PrintedEdition PrintedEdition { get; set; } = null!;

        public override string ToString()
        {
            return $"Товар: {PrintedEdition?.Title ?? "Неизвестно"}, Количество: {CurrentQuantity}";
        }
    }
}