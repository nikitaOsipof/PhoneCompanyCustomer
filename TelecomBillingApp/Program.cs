using System.Text;
using Microsoft.Extensions.DependencyInjection;
using TelecomBillingApp.Exceptions;
using TelecomBillingApp.Models;
using TelecomBillingApp.Repositories;
using TelecomBillingApp.Services;

namespace TelecomBillingApp;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var services = new ServiceCollection();
        services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
        services.AddSingleton<IBillingService, BillingService>();
        services.AddTransient<ITransactionExportService, TransactionExportService>();
        services.AddTransient<AppRunner>();

        using var provider = services.BuildServiceProvider();
        var app = provider.GetRequiredService<AppRunner>();
        await app.RunAsync();
    }
}

public class AppRunner
{
    private readonly ICustomerRepository _repository;
    private readonly IBillingService _billingService;
    private readonly ITransactionExportService _exportService;

    public AppRunner(
        ICustomerRepository repository,
        IBillingService billingService,
        ITransactionExportService exportService)
    {
        _repository = repository;
        _billingService = billingService;
        _exportService = exportService;
    }

    public async Task RunAsync()
    {
        // 1. Регистрация клиентов и тарифов из вашего примера
        var cpFree = new CallPlanFree2ndMinuteAfter10();
        var cpTcfm = new CallPlanTwiceCheaperFirst5Minutes(20);

        await _repository.AddAsync(new Customer("Иван Петров", 500m));
        await _repository.AddAsync(new Customer("Елена Иванова")); // по умолчанию 100 руб., простой тариф
        await _repository.AddAsync(new Customer("Петр Иванов", 500m, cpFree));
        await _repository.AddAsync(new Customer("Алина Апина", 100m, cpTcfm));

        // 2. Проведение звонков через службу биллинга
        await _billingService.ProcessCallAsync("Иван Петров", CallType.City, 20);
        await _billingService.ProcessCallAsync("Елена Иванова", CallType.Mobile, 25);
        await _billingService.ProcessCallAsync("Петр Иванов", CallType.City, 20);
        await _billingService.ProcessCallAsync("Алина Апина", CallType.Mobile, 25);

        await _billingService.ChangePlanAsync("Алина Апина", cpFree);

        // 3. Обработка бизнес-исключений (нехватка средств / неверные минуты)
        try
        {
            // Звонок на 250 мин по тарифу "каждая 2-я после 10 бесплатно" стоит 130 руб., у Алины осталось 80 руб.
            await _billingService.ProcessCallAsync("Алина Апина", CallType.Mobile, 250);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ОШИБКА БИЛЛИНГА]: {ex.Message}");
            Console.ResetColor();
        }
        catch (ArgumentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ОШИБКА ПАРАМЕТРОВ]: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            await _billingService.PrintStatementAsync("Алина Апина");
        }

        // 4. Экспорт транзакций клиента в JSON и CSV
        var ivan = await _repository.GetByNameAsync("Иван Петров");
        if (ivan != null)
        {
            await _exportService.ExportToJsonAsync(ivan.Transactions, "ivan_transactions.json");
            await _exportService.ExportToCsvAsync(ivan.Transactions, "ivan_transactions.csv");
        }

        // 5. Демонстрация сессии АТС с IAsyncDisposable
        Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ЗВОНКАМИ АТС ===\n");
        await _repository.AddAsync(new Customer("Алексей", 100.00m));

        try
        {
            // Используем await using для асинхронного освобождения ресурсов при выходе из блока
            await using (var session = new ActiveCallSession("Алексей", _billingService))
            {
                Console.WriteLine("Разговор идет...");
                await Task.Delay(3000);

                throw new Exception("Критическая ошибка: Потерян сигнал базовой станции.");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Сбой сети]: {ex.Message}");
            Console.ResetColor();
        }

        // Проверяем, что списание за 3 секунды (0.30 руб.) зафиксировалось в репозитории и выписке
        await _billingService.PrintStatementAsync("Алексей");
        Console.WriteLine("[Программа]: Код идет дальше. Клиент перешел в обычный режим ожидания.");


        /* 5. Демонстрация сессии АТС с IDisposable и перехватом сбоя связи
        Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ЗВОНКАМИ АТС ===\n");
        var alexey = new Customer("Алексей", 100.00m);
        await _repository.AddAsync(alexey);

        try
        {
            using (var session = new ActiveCallSession(alexey))
            {
                Console.WriteLine("Разговор идет...");
                await Task.Delay(3000); // Асинхронная задержка вместо блокирующего Thread.Sleep
                throw new Exception("Критическая ошибка: Потерян сигнал базовой станции.");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Сбой сети]: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\n[Программа]: Код идет дальше. Клиент перешел в обычный режим ожидания.");
        */
    }
}
