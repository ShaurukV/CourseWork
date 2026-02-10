using Data;
using DomainModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Solution;
using System.Text.Json;

// Отображение информации о приложении и разработчике при запуске
Console.WriteLine("==================================================");
Console.WriteLine("         PRINTED PRODUCTS WAREHOUSE");
Console.WriteLine("         Version: 1.00");
Console.WriteLine("         Creation Date: 10.02.2026");
Console.WriteLine("==================================================");
Console.WriteLine("         Developer: Veronika Shauruk LR-23-CS");
Console.WriteLine("         Location: Minsk");
Console.WriteLine("==================================================");
Console.WriteLine();
var services = new ServiceCollection();

// Регистрация контекста БД (SQLite для простоты)
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=printedproducts.db"));

// Регистрация репозиториев
services.AddScoped<IRepository<Publisher>, Repository<Publisher>>();
services.AddScoped<IRepository<PrintedEdition>, Repository<PrintedEdition>>();
services.AddScoped<IRepository<WarehouseItem>, Repository<WarehouseItem>>();

services.AddScoped<IPublishersRepository, PublishersRepository>();
services.AddScoped<IPrintedEditionsRepository, PrintedEditionsRepository>();
services.AddScoped<IWarehouseItemsRepository, WarehouseItemsRepository>();

services.AddScoped<AppMenu>();

var provider = services.BuildServiceProvider();

try
{
    using var scope = provider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Создаем базу данных в памяти
    await context.Database.EnsureCreatedAsync();

    // Запускаем меню приложения
    var menu = scope.ServiceProvider.GetRequiredService<AppMenu>();
    await menu.RunAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
    Console.WriteLine("Нажмите любую клавишу для выхода...");
    Console.ReadKey();
    Environment.ExitCode = 1;
}
