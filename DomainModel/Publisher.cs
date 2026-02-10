namespace DomainModel
{
    /// <summary>
    /// Издатель печатной продукции
    /// </summary>
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }

        // Связь с изданиями
        public virtual ICollection<PrintedEdition> PrintedEditions { get; set; } = new List<PrintedEdition>();

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}