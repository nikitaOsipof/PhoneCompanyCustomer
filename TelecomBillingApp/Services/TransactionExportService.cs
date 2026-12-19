using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using TelecomBillingApp.Models;

namespace TelecomBillingApp.Services;

public class TransactionExportService : ITransactionExportService
{
    public IEnumerable<Transaction> FilterTransactions(
        Customer customer,
        TransactionType? type = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        IEnumerable<Transaction> query = customer.Transactions;

        if (type.HasValue)
            query = query.Where(t => t.Type == type.Value);

        if (fromDate.HasValue)
            query = query.Where(t => t.Timestamp >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(t => t.Timestamp <= toDate.Value);

        return query.ToList();
    }

    public async Task ExportToJsonAsync(IEnumerable<Transaction> transactions, string filePath)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        string json = JsonSerializer.Serialize(transactions, options);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        Console.WriteLine($"[Экспорт] JSON сохранен в файл: {Path.GetFullPath(filePath)}");
    }

    public async Task ExportToCsvAsync(IEnumerable<Transaction> transactions, string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Timestamp;Type;Amount;Description");

        foreach (var tx in transactions)
        {
            string escapedDesc = $"\"{tx.Description.Replace("\"", "\"\"")}\"";
            sb.AppendLine($"{tx.Timestamp:yyyy-MM-dd HH:mm:ss};{tx.Type};{tx.Amount:F2};{escapedDesc}");
        }

        // UTF8 с BOM, чтобы Excel корректно открывал кириллицу
        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        Console.WriteLine($"[Экспорт] CSV сохранен в файл: {Path.GetFullPath(filePath)}");
    }
}
