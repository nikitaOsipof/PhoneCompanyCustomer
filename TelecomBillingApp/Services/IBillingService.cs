using TelecomBillingApp.Models;

namespace TelecomBillingApp.Services;

public interface IBillingService
{
    Task DepositAsync(string customerName, decimal amount);
    Task ProcessCallAsync(string customerName, CallType callType, int minutes);
    Task<decimal> ProcessTimedSessionAsync(string customerName, long secondsUsed, decimal pricePerSecond);
    Task ChangePlanAsync(string customerName, TariffPlan newPlan);
    Task PrintStatementAsync(string customerName);
}

/*
  метод ProcessTimedSessionAsync под защитой SemaphoreSlim списывает стоимость по времени соединения
  и сохраняет обновленного клиента в ICustomerRepository
 */