using Data;
using DomainModel;

namespace Solution;

public class AppMenu(
    AppDbContext context,
    IRepository<Publisher> publisherRepository,
    IPublishersRepository publishersRepository,
    IRepository<PrintedEdition> printedEditionRepository,
    IPrintedEditionsRepository printedEditionsRepository,
    IRepository<WarehouseItem> warehouseItemRepository,
    IWarehouseItemsRepository warehouseItemsRepository)
{
    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== СКЛАД ПЕЧАТНОЙ ПРОДУКЦИИ ===");
            Console.WriteLine("0. Инициализировать БД (тестовыми данными)");
            Console.WriteLine("1. CRUD — Издатели (Publisher)");
            Console.WriteLine("2. CRUD — Печатные издания (PrintedEdition)");
            Console.WriteLine("3. CRUD — Складские позиции (WarehouseItem)");
            Console.WriteLine("4. Поиск изданий");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите пункт: ");

            if (!int.TryParse(Console.ReadLine(), out var choice))
            {
                Console.WriteLine("Неверный ввод. Введите число.");
                continue;
            }

            switch (choice)
            {
                case 0:
                    await InitializeDatabaseAsync();
                    break;
                case 1:
                    await PublisherCrudMenuAsync();
                    break;
                case 2:
                    await PrintedEditionCrudMenuAsync();
                    break;
                case 3:
                    await WarehouseItemCrudMenuAsync();
                    break;
                case 4:
                    await SearchEditionsMenuAsync();
                    break;
                case 5:
                    Console.WriteLine("До свидания.");
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт.");
                    break;
            }
        }
    }

    private async Task InitializeDatabaseAsync()
    {
        await DataInitializer.InitializeAsync(context);
        Console.WriteLine("БД инициализирована.");
        Console.WriteLine("Создано: 30 издателей, 100 печатных изданий, 100 складских позиций.");
    }

    private static int? ReadId(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
            return null;
        return id;
    }

    private static string? ReadRequired(string prompt, string fieldName)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            Console.WriteLine($"Поле «{fieldName}» не может быть пустым.");
            return null;
        }
        return value;
    }

    private static decimal? ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), out var value))
            return value;
        return null;
    }

    // МЕНЮ 1: CRUD для Издателей
    private async Task PublisherCrudMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- УПРАВЛЕНИЕ ИЗДАТЕЛЯМИ ---");
            Console.WriteLine("1. Список всех издателей");
            Console.WriteLine("2. Поиск издателя по ID");
            Console.WriteLine("3. Создать издателя");
            Console.WriteLine("4. Обновить издателя");
            Console.WriteLine("5. Удалить издателя");
            Console.WriteLine("6. Поиск издателя по имени");
            Console.WriteLine("0. Назад");
            Console.Write("Выбор: ");

            if (!int.TryParse(Console.ReadLine(), out var crud))
            {
                Console.WriteLine("Неверный ввод.");
                continue;
            }
            if (crud == 0) return;

            switch (crud)
            {
                case 1:
                    var all = await publisherRepository.GetAllAsync();
                    Console.WriteLine($"Всего издателей: {all.Count}");
                    foreach (var p in all)
                        Console.WriteLine($"  ID: {p.Id}, Название: {p.Name}, Email: {p.Email}");
                    break;

                case 2:
                    var id = ReadId("ID издателя: ");
                    if (id is null) { Console.WriteLine("Некорректный ID."); break; }
                    var publisher = await publishersRepository.GetByIdAsync(id.Value);
                    if (publisher == null)
                        Console.WriteLine("Издатель не найден.");
                    else
                    {
                        Console.WriteLine($"ID: {publisher.Id}");
                        Console.WriteLine($"Название: {publisher.Name}");
                        Console.WriteLine($"Email: {publisher.Email}");
                        Console.WriteLine($"Изданий: {publisher.PrintedEditions?.Count ?? 0}");
                    }
                    break;

                case 3:
                    var name = ReadRequired("Название издателя: ", "Название");
                    if (name is null) break;

                    Console.Write("Email (опционально): ");
                    var email = Console.ReadLine()?.Trim();

                    var newPublisher = new Publisher
                    {
                        Name = name,
                        Email = string.IsNullOrEmpty(email) ? null : email
                    };
                    await publisherRepository.CreateAsync(newPublisher);
                    Console.WriteLine($"Создан издатель ID: {newPublisher.Id}");
                    break;

                case 4:
                    var updId = ReadId("ID издателя для обновления: ");
                    if (updId is null) { Console.WriteLine("Некорректный ID."); break; }
                    var publisherToUpdate = await publisherRepository.GetByIdAsync(updId.Value);
                    if (publisherToUpdate == null) { Console.WriteLine("Не найдено."); break; }

                    Console.Write("Новое название (Enter — оставить): ");
                    var newName = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(newName)) publisherToUpdate.Name = newName;

                    Console.Write("Новый email (Enter — оставить): ");
                    var newEmail = Console.ReadLine()?.Trim();
                    publisherToUpdate.Email = string.IsNullOrEmpty(newEmail) ? null : newEmail;

                    await publisherRepository.UpdateAsync(publisherToUpdate);
                    Console.WriteLine("Издатель обновлен.");
                    break;

                case 5:
                    var delId = ReadId("ID издателя для удаления: ");
                    if (delId is null) { Console.WriteLine("Некорректный ID."); break; }
                    var publisherToDelete = await publisherRepository.GetByIdAsync(delId.Value);
                    if (publisherToDelete == null) { Console.WriteLine("Не найдено."); break; }

                    Console.Write($"Удалить издателя '{publisherToDelete.Name}'? (y/n): ");
                    if (Console.ReadLine()?.ToLower() != "y") break;

                    await publisherRepository.DeleteAsync(publisherToDelete);
                    Console.WriteLine("Издатель удален.");
                    break;

                case 6:
                    Console.Write("Введите часть названия: ");
                    var searchName = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(searchName))
                    {
                        Console.WriteLine("Пустой поисковый запрос.");
                        break;
                    }
                    var foundPublishers = await publishersRepository.GetByNameAsync(searchName);
                    Console.WriteLine($"Найдено: {foundPublishers.Count}");
                    foreach (var p in foundPublishers)
                        Console.WriteLine($"  ID: {p.Id}, Название: {p.Name}, Email: {p.Email}");
                    break;

                default:
                    Console.WriteLine("Неизвестный пункт.");
                    break;
            }
        }
    }

    // МЕНЮ 2: CRUD для Печатных изданий
    private async Task PrintedEditionCrudMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- УПРАВЛЕНИЕ ПЕЧАТНЫМИ ИЗДАНИЯМИ ---");
            Console.WriteLine("1. Список всех изданий");
            Console.WriteLine("2. Найти издание по ID");
            Console.WriteLine("3. Создать издание");
            Console.WriteLine("4. Обновить издание");
            Console.WriteLine("5. Удалить издание");
            Console.WriteLine("0. Назад");
            Console.Write("Выбор: ");

            if (!int.TryParse(Console.ReadLine(), out var crud))
            {
                Console.WriteLine("Неверный ввод.");
                continue;
            }
            if (crud == 0) return;

            switch (crud)
            {
                case 1:
                    var all = await printedEditionRepository.GetAllAsync();
                    Console.WriteLine($"Всего изданий: {all.Count}");
                    foreach (var printedEdition in all)
                        Console.WriteLine($"  ID: {printedEdition.Id}, Название: {printedEdition.Title}, Тип: {printedEdition.EditionType}, Цена: {printedEdition.Price:C}");
                    break;

                case 2:
                    var id = ReadId("ID издания: ");
                    if (id is null) { Console.WriteLine("Некорректный ID."); break; }
                    var edition = await printedEditionsRepository.GetByIdAsync(id.Value);
                    if (edition == null)
                        Console.WriteLine("Издание не найдено.");
                    else
                    {
                        Console.WriteLine($"ID: {edition.Id}");
                        Console.WriteLine($"Название: {edition.Title}");
                        Console.WriteLine($"Тип: {edition.EditionType}");
                        Console.WriteLine($"Автор: {edition.Author ?? "Не указан"}");
                        Console.WriteLine($"Цена: {edition.Price:C}");
                        Console.WriteLine($"Издатель: {edition.Publisher?.Name ?? "Не указан"}");
                    }
                    break;

                case 3:
                    var title = ReadRequired("Название издания: ", "Название");
                    if (title is null) break;

                    Console.WriteLine("Тип издания:");
                    Console.WriteLine("1. Книга");
                    Console.WriteLine("2. Журнал");
                    Console.WriteLine("3. Газета");
                    Console.Write("Выберите тип (1-3): ");

                    EditionType type = EditionType.Book;
                    if (int.TryParse(Console.ReadLine(), out var t) && Enum.IsDefined(typeof(EditionType), t))
                        type = (EditionType)t;
                    else
                        Console.WriteLine($"Неверный тип. Будет использован тип по умолчанию: {type}");

                    Console.Write("Автор (опционально): ");
                    var author = Console.ReadLine()?.Trim();

                    var price = ReadDecimal("Цена: ");
                    if (price is null || price <= 0)
                    {
                        Console.WriteLine("Некорректная цена.");
                        break;
                    }

                    // Выбор издателя
                    var publishers = await publisherRepository.GetAllAsync();
                    Console.WriteLine("\nСписок издателей:");
                    foreach (var p in publishers)
                        Console.WriteLine($"  ID: {p.Id}, Название: {p.Name}");

                    Console.Write("ID издателя (Enter - без издателя): ");
                    var publisherIdInput = Console.ReadLine()?.Trim();
                    int? publisherId = null;
                    if (!string.IsNullOrEmpty(publisherIdInput) && int.TryParse(publisherIdInput, out var pid) && pid > 0)
                        publisherId = pid;

                    var newEdition = new PrintedEdition
                    {
                        Title = title,
                        EditionType = type,
                        Author = string.IsNullOrEmpty(author) ? null : author,
                        Price = price.Value,
                        PublisherId = publisherId
                    };

                    await printedEditionRepository.CreateAsync(newEdition);
                    Console.WriteLine($"Создано издание ID: {newEdition.Id}");

                    // Создать складскую позицию
                    Console.Write("Создать складскую позицию с начальным количеством? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        Console.Write("Начальное количество: ");
                        if (int.TryParse(Console.ReadLine(), out var initialQty) && initialQty >= 0)
                        {
                            var warehouseItem = new WarehouseItem
                            {
                                PrintedEditionId = newEdition.Id,
                                CurrentQuantity = initialQty
                            };
                            await warehouseItemRepository.CreateAsync(warehouseItem);
                            Console.WriteLine("Складская позиция создана.");
                        }
                    }
                    break;

                case 4:
                    var updId = ReadId("ID издания для обновления: ");
                    if (updId is null) { Console.WriteLine("Некорректный ID."); break; }
                    var editionToUpdate = await printedEditionRepository.GetByIdAsync(updId.Value);
                    if (editionToUpdate == null) { Console.WriteLine("Не найдено."); break; }

                    Console.Write("Новое название (Enter — оставить): ");
                    var newTitle = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(newTitle)) editionToUpdate.Title = newTitle;

                    Console.Write("Новый автор (Enter — оставить, 'none' - удалить): ");
                    var newAuthor = Console.ReadLine()?.Trim();
                    if (newAuthor == "none")
                        editionToUpdate.Author = null;
                    else if (!string.IsNullOrEmpty(newAuthor))
                        editionToUpdate.Author = newAuthor;

                    Console.Write("Новая цена (Enter — оставить): ");
                    var newPriceInput = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(newPriceInput) && decimal.TryParse(newPriceInput, out var newPrice))
                        editionToUpdate.Price = newPrice;

                    await printedEditionRepository.UpdateAsync(editionToUpdate);
                    Console.WriteLine("Издание обновлено.");
                    break;

                case 5:
                    var delId = ReadId("ID издания для удаления: ");
                    if (delId is null) { Console.WriteLine("Некорректный ID."); break; }
                    var editionToDelete = await printedEditionRepository.GetByIdAsync(delId.Value);
                    if (editionToDelete == null) { Console.WriteLine("Не найдено."); break; }

                    Console.Write($"Удалить издание '{editionToDelete.Title}'? (y/n): ");
                    if (Console.ReadLine()?.ToLower() != "y") break;

                    await printedEditionRepository.DeleteAsync(editionToDelete);
                    Console.WriteLine("Издание удалено.");
                    break;

                default:
                    Console.WriteLine("Неизвестный пункт.");
                    break;
            }
        }
    }

    // МЕНЮ 3: CRUD для Складских позиций
    private async Task WarehouseItemCrudMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- УПРАВЛЕНИЕ СКЛАДОМ ---");
            Console.WriteLine("1. Список всех позиций");
            Console.WriteLine("2. Найти позицию по ID");
            Console.WriteLine("3. Создать позицию");
            Console.WriteLine("4. Обновить позицию");
            Console.WriteLine("5. Удалить позицию");
            Console.WriteLine("0. Назад");
            Console.Write("Выбор: ");

            if (!int.TryParse(Console.ReadLine(), out var crud))
            {
                Console.WriteLine("Неверный ввод.");
                continue;
            }
            if (crud == 0) return;

            switch (crud)
            {
                case 1:
                    var all = await warehouseItemRepository.GetAllAsync();
                    Console.WriteLine($"Всего позиций: {all.Count}");
                    foreach (var warehouseItem in all)
                    {
                        var edition = await printedEditionRepository.GetByIdAsync(warehouseItem.PrintedEditionId);
                        Console.WriteLine($"  ID: {warehouseItem.Id}, Издание: {edition?.Title ?? "Не найдено"}, Количество: {warehouseItem.CurrentQuantity}");
                    }
                    break;

                case 2:
                    var id = ReadId("ID складской позиции: ");
                    if (id is null) { Console.WriteLine("Некорректный ID."); break; }
                    var item = await warehouseItemsRepository.GetByIdAsync(id.Value);
                    if (item == null)
                        Console.WriteLine("Позиция не найдена.");
                    else
                    {
                        Console.WriteLine($"ID: {item.Id}");
                        Console.WriteLine($"Количество: {item.CurrentQuantity}");
                        if (item.PrintedEdition != null)
                        {
                            Console.WriteLine($"Издание: {item.PrintedEdition.Title}");
                            Console.WriteLine($"Тип: {item.PrintedEdition.EditionType}");
                            Console.WriteLine($"Цена: {item.PrintedEdition.Price:C}");
                            Console.WriteLine($"Издатель: {item.PrintedEdition.Publisher?.Name ?? "Не указан"}");
                            Console.WriteLine($"Стоимость запаса: {item.CurrentQuantity * item.PrintedEdition.Price:C}");
                        }
                    }
                    break;

                case 3:
                    var editionId = ReadId("ID издания: ");
                    if (editionId is null) { Console.WriteLine("Некорректный ID."); break; }

                    // Проверка, существует ли уже позиция
                    var exists = await warehouseItemsRepository.ExistsForPrintedEditionAsync(editionId.Value);
                    if (exists)
                    {
                        Console.WriteLine("Для этого издания уже существует складская позиция.");
                        break;
                    }

                    var quantity = ReadId("Начальное количество: ");
                    if (quantity is null || quantity < 0)
                    {
                        Console.WriteLine("Некорректное количество.");
                        break;
                    }

                    var newItem = new WarehouseItem
                    {
                        PrintedEditionId = editionId.Value,
                        CurrentQuantity = quantity.Value
                    };

                    await warehouseItemRepository.CreateAsync(newItem);
                    Console.WriteLine($"Создана складская позиция ID: {newItem.Id}");
                    break;

                case 4:
                    var updId = ReadId("ID позиции для обновления: ");
                    if (updId is null) { Console.WriteLine("Некорректный ID."); break; }
                    var itemToUpdate = await warehouseItemRepository.GetByIdAsync(updId.Value);
                    if (itemToUpdate == null) { Console.WriteLine("Не найдено."); break; }

                    Console.Write("Новое количество: ");
                    if (!int.TryParse(Console.ReadLine(), out var newQty) || newQty < 0)
                    {
                        Console.WriteLine("Некорректное количество.");
                        break;
                    }

                    itemToUpdate.CurrentQuantity = newQty;
                    await warehouseItemRepository.UpdateAsync(itemToUpdate);
                    Console.WriteLine("Позиция обновлена.");
                    break;

                case 5:
                    var delId = ReadId("ID позиции для удаления: ");
                    if (delId is null) { Console.WriteLine("Некорректный ID."); break; }
                    var itemToDelete = await warehouseItemRepository.GetByIdAsync(delId.Value);
                    if (itemToDelete == null) { Console.WriteLine("Не найдено."); break; }

                    var editionForDelete = await printedEditionRepository.GetByIdAsync(itemToDelete.PrintedEditionId);
                    Console.Write($"Удалить позицию для издания '{editionForDelete?.Title}'? (y/n): ");
                    if (Console.ReadLine()?.ToLower() != "y") break;

                    await warehouseItemRepository.DeleteAsync(itemToDelete);
                    Console.WriteLine("Позиция удалена.");
                    break;

                default:
                    Console.WriteLine("Неизвестный пункт.");
                    break;
            }
        }
    }

    // МЕНЮ 4: Поиск изданий
    private async Task SearchEditionsMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- ПОИСК ИЗДАНИЙ ---");
            Console.WriteLine("1. Поиск по названию");
            Console.WriteLine("2. Поиск по автору");
            Console.WriteLine("3. Поиск по типу");
            Console.WriteLine("4. Поиск по издателю");
            Console.WriteLine("5. Поиск по диапазону цен");
            Console.WriteLine("0. Назад");
            Console.Write("Выбор: ");

            if (!int.TryParse(Console.ReadLine(), out var choice))
            {
                Console.WriteLine("Неверный ввод.");
                continue;
            }
            if (choice == 0) return;

            IReadOnlyList<PrintedEdition> results = Array.Empty<PrintedEdition>();
            switch (choice)
            {
                case 1:
                    Console.Write("Введите часть названия: ");
                    var title = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(title))
                    {
                        Console.WriteLine("Пустой запрос.");
                        break;
                    }
                    results = await printedEditionsRepository.SearchByTitleAsync(title);
                    break;

                case 2:
                    Console.Write("Введите имя автора: ");
                    var author = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(author))
                    {
                        Console.WriteLine("Пустой запрос.");
                        break;
                    }
                    results = await printedEditionsRepository.GetByAuthorAsync(author);
                    break;

                case 3:
                    Console.WriteLine("Тип издания:");
                    Console.WriteLine("1. Книга");
                    Console.WriteLine("2. Журнал");
                    Console.WriteLine("3. Газета");
                    Console.Write("Выберите тип: ");

                    if (!int.TryParse(Console.ReadLine(), out var typeChoice) || !Enum.IsDefined(typeof(EditionType), typeChoice))
                    {
                        Console.WriteLine("Неверный тип.");
                        break;
                    }
                    results = await printedEditionsRepository.GetByEditionTypeAsync((EditionType)typeChoice);
                    break;

                case 4:
                    var publisherId = ReadId("ID издателя: ");
                    if (publisherId is null) break;
                    results = await printedEditionsRepository.GetByPublisherIdAsync(publisherId.Value);
                    break;

                case 5:
                    var minPrice = ReadDecimal("Минимальная цена: ");
                    var maxPrice = ReadDecimal("Максимальная цена: ");
                    if (minPrice is null || maxPrice is null || minPrice > maxPrice)
                    {
                        Console.WriteLine("Некорректный диапазон цен.");
                        break;
                    }
                    results = await printedEditionsRepository.GetByPriceRangeAsync(minPrice.Value, maxPrice.Value);
                    break;

                default:
                    Console.WriteLine("Неизвестный пункт.");
                    continue;
            }

            if (results != null)
            {
                Console.WriteLine($"Найдено: {results.Count} изданий");
                foreach (var edition in results)
                {
                    var stock = await warehouseItemsRepository.GetByPrintedEditionAsync(edition.Id);
                    Console.WriteLine($"  ID: {edition.Id}, Название: {edition.Title}");
                    Console.WriteLine($"    Тип: {edition.EditionType}, Автор: {edition.Author ?? "Не указан"}");
                    Console.WriteLine($"    Цена: {edition.Price:C}, На складе: {stock?.CurrentQuantity ?? 0} шт.");
                    Console.WriteLine($"    Издатель: {edition.Publisher?.Name ?? "Не указан"}");
                }
            }
        }
    }
}