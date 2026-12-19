/*
 * ActiveCallSession реализует IAsyncDisposable и принимает IBillingService вместо прямого доступа
 * к объекту Customer. Это гарантирует, что при выходе из блока await using (даже при исключении) 
 * произойдет корректное асинхронное сохранение в репозиторий
*/

using System.Diagnostics;

namespace TelecomBillingApp.Services;

public class ActiveCallSession : IAsyncDisposable
{
    private readonly string _customerName;
    private readonly IBillingService _billingService;
    private readonly decimal _pricePerSecond;
    private readonly Stopwatch _timer;
    private bool _isDisposed;

    public ActiveCallSession(string customerName, IBillingService billingService, decimal pricePerSecond = 0.10m)
    {
        _customerName = customerName;
        _billingService = billingService;
        _pricePerSecond = pricePerSecond;

        Console.WriteLine($"[АТС]: Линия захвачена. Начат звонок для клиента: {_customerName}.");
        _timer = Stopwatch.StartNew();
    }

    public async ValueTask DisposeAsync()
    {
        if (_isDisposed) return;
        _isDisposed = true;

        _timer.Stop();
        long secondsUsed = Math.Max(1, _timer.ElapsedMilliseconds / 1000);

        // Асинхронно списываем средства и сохраняем состояние в репозитории через BillingService
        decimal charged = await _billingService.ProcessTimedSessionAsync(_customerName, secondsUsed, _pricePerSecond);

        Console.WriteLine("\n[IAsyncDisposable]: Сработал метод DisposeAsync(). Трубка повешена.");
        Console.WriteLine($"[АТС]: Линия связи освобождена. Длительность: {secondsUsed} сек.");
        Console.WriteLine($"[Биллинг]: Списано {charged:C} со счета клиента {_customerName}.");
    }
}

/*

using System.Diagnostics;
using TelecomBillingApp.Models;

namespace TelecomBillingApp.Services;

public class ActiveCallSession : IDisposable
{
    private readonly Customer _customer;
    private readonly decimal _pricePerSecond = 0.10m; // 6 руб/мин по защищенной линии
    private readonly Stopwatch _timer;
    private bool _isDisposed;

    public ActiveCallSession(Customer client)
    {
        _customer = client;
        Console.WriteLine($"[АТС]: Линия захвачена. Начат звонок для клиента: {_customer.Name}.");
        _timer = Stopwatch.StartNew();
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        _timer.Stop();
        long secondsUsed = Math.Max(1, _timer.ElapsedMilliseconds / 1000);
        decimal totalCost = secondsUsed * _pricePerSecond;

        // Используем метод модели, чтобы списание попало в историю транзакций
        decimal actualCharge = Math.Min(_customer.Balance, totalCost);
        if (actualCharge > 0)
        {
            _customer.DeductBalance(actualCharge, $"Защищенная линия АТС ({secondsUsed} сек.)");
        }

        Console.WriteLine("\n[IDisposable]: Сработал метод Dispose(). Трубка повешена.");
        Console.WriteLine($"[АТС]: Линия связи освобождена. Длительность: {secondsUsed} сек.");
        Console.WriteLine($"[Биллинг]: Списано {actualCharge:C}. Текущий баланс {_customer.Name}: {_customer.Balance:C}");

        _isDisposed = true;
    }
}
*/