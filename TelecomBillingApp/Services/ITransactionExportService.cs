using TelecomBillingApp.Models;

namespace TelecomBillingApp.Services;

public interface ITransactionExportService
{
    IEnumerable<Transaction> FilterTransactions(
        Customer customer,
        TransactionType? type = null,
        DateTime? fromDate = null,
        DateTime? toDate = null);

    Task ExportToJsonAsync(IEnumerable<Transaction> transactions, string filePath);
    Task ExportToCsvAsync(IEnumerable<Transaction> transactions, string filePath);
}
