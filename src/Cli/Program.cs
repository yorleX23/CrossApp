using Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Core.Abstractions;
using Core.Configuration;
using Core.Domain;
using Core.Events;
using Core.Reports;
using Core.Services;
using Core.Storage;
using Microsoft.Extensions.Configuration;

// 1. Токен скасування (Ctrl+C)
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

// 2. Збирання конфігурації
var envName = Environment.GetEnvironmentVariable("CROSSAPP_ENVIRONMENT") ?? "Development";

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{envName}.json", optional: true)
    .AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
    .AddEnvironmentVariables(prefix: "CROSSAPP_")
    .AddCommandLine(args)
    .Build();

var options = config.Get<AppOptions>() ?? new AppOptions();

// Підтримка простої змінної CROSSAPP_DATA_PATH
var legacy = Environment.GetEnvironmentVariable("CROSSAPP_DATA_PATH");
var storage = new AppOptions.StorageOptions
{
    DataPath = string.IsNullOrWhiteSpace(legacy) ? options.Storage.DataPath : legacy,
    FileName = options.Storage.FileName
};

var resolvedDataPath = storage.ResolveFullPath(AppContext.BaseDirectory);
var apiKey = config["Integration:ApiKey"];

// 3. Ініціалізація сервісу
ICatalogStore store = new FileCatalogStore(resolvedDataPath);
var service = new CatalogService(store);

// 4. Обов'язковий вивід згідно з методичкою
Console.WriteLine($"Файл даних: {resolvedDataPath}");
Console.WriteLine(apiKey is null ? "ApiKey: не заданий" : $"ApiKey: присутній, довжина {apiKey.Length}");

// 5. Обробка CLI команд
var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";
var items = service.All();

switch (command)
{
    case "export":
        // Якщо склад порожній — додамо тестові товари для демонстрації експорту
        if (items.Count == 0)
        {
            service.Add("A-100", "Цемент М400", options.Warehouse.DefaultUnit, 40);
            service.Add("B-200", "Пісок річковий", "мішок", 15);
            service.Add("C-300", "Цегла червона", "шт", 120);
            items = service.All();
        }
        Console.WriteLine($"Експортовано {items.Count} записи.");
        break;

    case "import":
        try
        {
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, timeoutCts.Token);

            var importer = new JsonCatalogImporter();
            var progress = new Progress<int>(p => Console.Write($"\rПрогрес: {p}%   "));

            var added = await service.ImportAsync(importer, resolvedDataPath, progress, linkedCts.Token);
            Console.WriteLine();
            Console.WriteLine($"Імпортовано записів: {added}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nІмпорт скасовано (через Ctrl+C або тайм-аут).");
        }
        catch (DomainException ex)
        {
            Console.WriteLine($"\nДані відхилено: {ex.Message}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"\nФайл не знайдено: {resolvedDataPath}");
        }
        break;

    case "report-top":
        Print(ReportService.TopByQuantity(items, 5));
        break;

    case "report-low":
        Print(ReportService.LowStock(items, 10));
        break;

    case "report-groups":
        foreach (var g in ReportService.ByUnit(items))
            Console.WriteLine($" {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;

    case "report-sum":
        var t = ReportService.Totals(items);
        Console.WriteLine($"позицій {t.Items}, всього {t.Total}, середнє {t.Average:F2}, макс {t.Max}");
        break;

    default:
        Console.WriteLine("Доступні команди: export | import | report-top | report-low | report-groups | report-sum");
        break;
}

static void Print(IReadOnlyList<StockLine> lines)
{
    foreach (var l in lines)
        Console.WriteLine($" {l.Sku,-10} {l.Name,-22} {l.Quantity,6} {l.Unit}");
}