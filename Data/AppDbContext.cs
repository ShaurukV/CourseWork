using DomainModel;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<PrintedEdition> PrintedEditions => Set<PrintedEdition>();
    public DbSet<WarehouseItem> WarehouseItems => Set<WarehouseItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Конфигурация для Publisher
        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Email)
                .HasMaxLength(100);

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("IX_Publishers_Name");

            // Связь один-ко-многим с PrintedEdition
            entity.HasMany(e => e.PrintedEditions)
                .WithOne(e => e.Publisher)
                .HasForeignKey(e => e.PublisherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Конфигурация для PrintedEdition
        modelBuilder.Entity<PrintedEdition>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(e => e.Author)
                .HasMaxLength(100);

            entity.Property(e => e.Price)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.EditionType)
                .IsRequired()
                .HasConversion<string>() // Сохраняем как строку в БД
                .HasMaxLength(50);

            entity.HasIndex(e => e.Title)
                .HasDatabaseName("IX_PrintedEditions_Title");

            entity.HasIndex(e => e.Author)
                .HasDatabaseName("IX_PrintedEditions_Author");

            entity.HasIndex(e => e.PublisherId)
                .HasDatabaseName("IX_PrintedEditions_PublisherId");

            entity.HasIndex(e => e.EditionType)
                .HasDatabaseName("IX_PrintedEditions_EditionType");

            // Связь с Publisher
            entity.HasOne(e => e.Publisher)
                .WithMany(e => e.PrintedEditions)
                .HasForeignKey(e => e.PublisherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Конфигурация для WarehouseItem
        modelBuilder.Entity<WarehouseItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.CurrentQuantity)
                .IsRequired();

            // Связь с PrintedEdition
            entity.HasOne(e => e.PrintedEdition)
                .WithMany() // PrintedEdition не имеет навигации к WarehouseItem
                .HasForeignKey(e => e.PrintedEditionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.PrintedEditionId)
                .IsUnique() // Один PrintedEdition может иметь только один WarehouseItem
                .HasDatabaseName("IX_WarehouseItems_PrintedEditionId");
        });

    }

    // Метод для настройки конфигурации (если используется без DI)
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Для разработки можно использовать SQLite
            optionsBuilder.UseSqlite("Data Source=printedproducts.db");
        }
    }

    // Метод для автоматического применения миграций и начального заполнения данных
    public async Task InitializeDatabaseAsync(bool recreate = false)
    {
        try
        {
            if (recreate)
            {
                await Database.EnsureDeletedAsync();
            }

            await Database.EnsureCreatedAsync();

            // Если таблицы пустые, заполняем начальными данными
            if (!Publishers.Any())
            {
                var publishers = new[]
                {
                    new Publisher { Name = "Технопресс", Email = "info@techpress.ru" },
                    new Publisher { Name = "Книжный мир", Email = "contact@bookworld.ru" },
                    new Publisher { Name = "Издательство АСТ", Email = "ast@ast.ru" },
                    new Publisher { Name = "Эксмо", Email = "info@eksmo.ru" },
                    new Publisher { Name = "Манн, Иванов и Фербер", Email = "info@mann-ivanov-ferber.ru" }
                };

                await Publishers.AddRangeAsync(publishers);
                await SaveChangesAsync();

                var printedEditions = new[]
                {
                    // Технопресс
                    new PrintedEdition
                    {
                        Title = "Программирование на C# для начинающих",
                        Author = "Джон Смит",
                        EditionType = EditionType.Book,
                        Price = 1500m,
                        PublisherId = publishers[0].Id
                    },
                    new PrintedEdition
                    {
                        Title = "Компьютерный мир",
                        EditionType = EditionType.Magazine,
                        Price = 450m,
                        PublisherId = publishers[0].Id
                    },
                    
                    // Книжный мир
                    new PrintedEdition
                    {
                        Title = "Война и мир",
                        Author = "Лев Толстой",
                        EditionType = EditionType.Book,
                        Price = 1200m,
                        PublisherId = publishers[1].Id
                    },
                    new PrintedEdition
                    {
                        Title = "National Geographic",
                        EditionType = EditionType.Magazine,
                        Price = 350m,
                        PublisherId = publishers[1].Id
                    },
                    
                    // АСТ
                    new PrintedEdition
                    {
                        Title = "Преступление и наказание",
                        Author = "Фёдор Достоевский",
                        EditionType = EditionType.Book,
                        Price = 950m,
                        PublisherId = publishers[2].Id
                    },
                    new PrintedEdition
                    {
                        Title = "Комсомольская правда",
                        EditionType = EditionType.Newspaper,
                        Price = 50m,
                        PublisherId = publishers[2].Id
                    },
                    
                    // Эксмо
                    new PrintedEdition
                    {
                        Title = "Мастер и Маргарита",
                        Author = "Михаил Булгаков",
                        EditionType = EditionType.Book,
                        Price = 1100m,
                        PublisherId = publishers[3].Id
                    },
                    
                    // Манн, Иванов и Фербер
                    new PrintedEdition
                    {
                        Title = "Бизнес-журнал",
                        EditionType = EditionType.Magazine,
                        Price = 600m,
                        PublisherId = publishers[4].Id
                    }
                };

                await PrintedEditions.AddRangeAsync(printedEditions);
                await SaveChangesAsync();

                var warehouseItems = new[]
                {
                    new WarehouseItem { PrintedEditionId = printedEditions[0].Id, CurrentQuantity = 50 },
                    new WarehouseItem { PrintedEditionId = printedEditions[1].Id, CurrentQuantity = 200 },
                    new WarehouseItem { PrintedEditionId = printedEditions[2].Id, CurrentQuantity = 30 },
                    new WarehouseItem { PrintedEditionId = printedEditions[3].Id, CurrentQuantity = 150 },
                    new WarehouseItem { PrintedEditionId = printedEditions[4].Id, CurrentQuantity = 45 },
                    new WarehouseItem { PrintedEditionId = printedEditions[5].Id, CurrentQuantity = 500 },
                    new WarehouseItem { PrintedEditionId = printedEditions[6].Id, CurrentQuantity = 80 },
                    new WarehouseItem { PrintedEditionId = printedEditions[7].Id, CurrentQuantity = 120 }
                };

                await WarehouseItems.AddRangeAsync(warehouseItems);
                await SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error initializing database", ex);
        }
    }
}