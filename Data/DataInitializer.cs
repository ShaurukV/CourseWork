using DomainModel;
using Microsoft.EntityFrameworkCore;

namespace Data;

public static class DataInitializer
{
    private static readonly string[] PublisherNames =
    {
        "Технопресс", "Книжный мир", "Издательство АСТ", "Эксмо",
        "Манн, Иванов и Фербер", "Питер", "Альпина Паблишер", "Росмэн",
        "Дрофа", "Просвещение", "Феникс", "Вече",
        "Азбука", "Амфора", "Вагриус", "Время",
        "Литрес", "Олма", "Рипол", "Слово",
        "Терра", "Центрполиграф", "Эксмо-Пресс", "Яуза",
        "Махаон", "Белый город", "Речь", "Нигма",
        "Самокат", "КомпасГид"
    };

    private static readonly string[] BookTitles =
    {
        "Программирование на C#", "Война и мир", "Преступление и наказание",
        "Мастер и Маргарита", "Анна Каренина", "Евгений Онегин",
        "Отцы и дети", "Герой нашего времени", "Мертвые души",
        "Идиот", "Братья Карамазовы", "Белая гвардия",
        "Тихий Дон", "Доктор Живаго", "12 стульев",
        "Золотой теленок", "Собачье сердце", "Роковые яйца",
        "Понедельник начинается в субботу", "Пикник на обочине",
        "Сталкер", "Метро 2033", "Ночной дозор",
        "Дозоры", "Лабиринт отражений", "Аутодафе",
        "Факап", "Код да Винчи", "Ангелы и демоны",
        "Гарри Поттер и философский камень"
    };

    private static readonly string[] MagazineTitles =
    {
        "National Geographic", "Forbes", "Vogue", "Cosmopolitan",
        "GQ", "Esquire", "Time", "Newsweek",
        "Компьютерный мир", "Мир ПК", "Хакер", "Игромания",
        "Авторевю", "За рулем", "Техника молодежи",
        "Наука и жизнь", "Вокруг света", "GEO",
        "Maxim", "Playboy", "Marie Claire", "ELLE",
        "Burda", "Домашний очаг", "Лиза", "Караван",
        "Огонек", "Русский репортер", "Эксперт", "Коммерсант"
    };

    private static readonly string[] NewspaperTitles =
    {
        "The New York Times", "Washington Post", "Wall Street Journal",
        "The Guardian", "Daily Telegraph", "Le Monde",
        "Frankfurter Allgemeine", "Комсомольская правда",
        "Московский комсомолец", "Аргументы и факты",
        "Известия", "Российская газета", "Ведомости",
        "Коммерсантъ", "Новая газета", "Советский спорт",
        "Спорт-Экспресс", "Вечерняя Москва", "Метро",
        "The Times", "Financial Times", "USA Today",
        "Los Angeles Times", "Chicago Tribune", "Boston Globe",
        "The Independent", "Daily Mail", "The Sun",
        "Mirror", "Daily Star"
    };

    private static readonly string[] Authors =
    {
        "Лев Толстой", "Фёдор Достоевский", "Михаил Булгаков",
        "Александр Пушкин", "Антон Чехов", "Николай Гоголь",
        "Иван Тургенев", "Михаил Лермонтов", "Александр Грибоедов",
        "Владимир Набоков", "Сергей Есенин", "Анна Ахматова",
        "Марина Цветаева", "Борис Пастернак", "Александр Солженицын",
        "Михаил Шолохов", "Иван Бунин", "Джон Смит",
        "Марк Твен", "Эрнест Хемингуэй", "Фрэнсис Скотт Фицджеральд",
        "Джордж Оруэлл", "Рэй Брэдбери", "Стивен Кинг",
        "Джоан Роулинг", "Дэн Браун", "Джордж Мартин",
        "Джон Толкин", "Агата Кристи", "Артур Конан Дойль"
    };

    private static readonly string[] EmailDomains =
    {
        "gmail.com", "yahoo.com", "hotmail.com", "outlook.com",
        "mail.ru", "yandex.ru", "rambler.ru", "bk.ru",
        "list.ru", "inbox.ru", "icloud.com", "protonmail.com"
    };

    public static async Task InitializeAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Publishers.AnyAsync())
            return;

        // Создаем издателей
        var publishers = new List<Publisher>();
        var random = new Random();

        for (int i = 0; i < 30; i++)
        {
            var publisherName = PublisherNames[i % PublisherNames.Length];
            var email = $"{publisherName.ToLower().Replace(" ", ".")}@{EmailDomains[random.Next(EmailDomains.Length)]}";

            publishers.Add(new Publisher
            {
                Name = publisherName + (i > PublisherNames.Length ? $" {i / PublisherNames.Length + 1}" : ""),
                Email = email
            });
        }

        await context.Publishers.AddRangeAsync(publishers);
        await context.SaveChangesAsync();

        // Создаем печатные издания
        var editionTypes = Enum.GetValues<EditionType>();
        var printedEditions = new List<PrintedEdition>();

        for (int i = 0; i < 100; i++) // 100 различных изданий
        {
            var editionType = editionTypes[i % editionTypes.Length];
            string title;
            string? author = null;

            switch (editionType)
            {
                case EditionType.Book:
                    title = BookTitles[i % BookTitles.Length];
                    author = Authors[random.Next(Authors.Length)];
                    break;
                case EditionType.Magazine:
                    title = MagazineTitles[i % MagazineTitles.Length];
                    break;
                case EditionType.Newspaper:
                    title = NewspaperTitles[i % NewspaperTitles.Length];
                    break;
                default:
                    title = "Неизвестное издание";
                    break;
            }

            printedEditions.Add(new PrintedEdition
            {
                Title = title + (i > 50 ? $" - Выпуск {i - 49}" : ""),
                EditionType = editionType,
                Author = author,
                Price = GetRandomPrice(editionType, random),
                PublisherId = publishers[random.Next(publishers.Count)].Id
            });
        }

        await context.PrintedEditions.AddRangeAsync(printedEditions);
        await context.SaveChangesAsync();

        // Создаем складские позиции
        var warehouseItems = new List<WarehouseItem>();

        foreach (var edition in printedEditions)
        {
            warehouseItems.Add(new WarehouseItem
            {
                PrintedEditionId = edition.Id,
                CurrentQuantity = random.Next(0, 1000) // Случайное количество от 0 до 999
            });
        }

        await context.WarehouseItems.AddRangeAsync(warehouseItems);
        await context.SaveChangesAsync();
    }

    public static async Task InitializeAsync(AppDbContext context, bool forceRecreate = false)
    {
        await context.Database.EnsureCreatedAsync();

        // Если forceRecreate = true, очищаем базу
        if (forceRecreate || !await context.Publishers.AnyAsync())
        {
            // Очищаем таблицы в правильном порядке из-за внешних ключей
            context.WarehouseItems.RemoveRange(context.WarehouseItems);
            context.PrintedEditions.RemoveRange(context.PrintedEditions);
            context.Publishers.RemoveRange(context.Publishers);
            await context.SaveChangesAsync();

            // Создаем издателей
            var publishers = new List<Publisher>();
            var random = new Random();

            for (int i = 0; i < 30; i++)
            {
                var publisherName = PublisherNames[i % PublisherNames.Length];
                var email = $"{publisherName.ToLower().Replace(" ", ".")}@{EmailDomains[random.Next(EmailDomains.Length)]}";

                publishers.Add(new Publisher
                {
                    Name = publisherName + (i > PublisherNames.Length ? $" {i / PublisherNames.Length + 1}" : ""),
                    Email = email
                });
            }

            await context.Publishers.AddRangeAsync(publishers);
            await context.SaveChangesAsync();

            // Создаем печатные издания
            var editionTypes = Enum.GetValues<EditionType>();
            var printedEditions = new List<PrintedEdition>();

            for (int i = 0; i < 100; i++) // 100 различных изданий
            {
                var editionType = editionTypes[i % editionTypes.Length];
                string title;
                string? author = null;

                switch (editionType)
                {
                    case EditionType.Book:
                        title = BookTitles[i % BookTitles.Length];
                        author = Authors[random.Next(Authors.Length)];
                        break;
                    case EditionType.Magazine:
                        title = MagazineTitles[i % MagazineTitles.Length];
                        break;
                    case EditionType.Newspaper:
                        title = NewspaperTitles[i % NewspaperTitles.Length];
                        break;
                    default:
                        title = "Неизвестное издание";
                        break;
                }

                printedEditions.Add(new PrintedEdition
                {
                    Title = title + (i > 50 ? $" - Выпуск {i - 49}" : ""),
                    EditionType = editionType,
                    Author = author,
                    Price = GetRandomPrice(editionType, random),
                    PublisherId = publishers[random.Next(publishers.Count)].Id
                });
            }

            await context.PrintedEditions.AddRangeAsync(printedEditions);
            await context.SaveChangesAsync();

            // Создаем складские позиции
            var warehouseItems = new List<WarehouseItem>();

            foreach (var edition in printedEditions)
            {
                warehouseItems.Add(new WarehouseItem
                {
                    PrintedEditionId = edition.Id,
                    CurrentQuantity = random.Next(0, 1000) // Случайное количество от 0 до 999
                });
            }

            await context.WarehouseItems.AddRangeAsync(warehouseItems);
            await context.SaveChangesAsync();
        }
    }


    private static decimal GetRandomPrice(EditionType editionType, Random random)
    {
        return editionType switch
        {
            EditionType.Book => random.Next(200, 5000), // Книги 200-5000 руб
            EditionType.Magazine => random.Next(100, 1000), // Журналы 100-1000 руб
            EditionType.Newspaper => random.Next(10, 200), // Газеты 10-200 руб
            _ => random.Next(50, 500) // По умолчанию
        };
    }
}