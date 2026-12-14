using System;
using System.Text;

namespace TelecomEvents
{
    // Класс с деталями события (паспорт события)
    public class TrafficEventArgs : EventArgs
    {
        public string ClientId { get; }
        public double Megabytes { get; }

        public TrafficEventArgs(string clientId, double mb) => (ClientId, Megabytes) = (clientId, mb);
    }

    // 1. ИЗДАТЕЛЬ (Датчик, который будет генерировать событие)
    public class TrafficSensor
    {
        // Объявляем событие. 
        // Используем встроенный в .NET делегат EventHandler, заточенный под события
        public event EventHandler<TrafficEventArgs>? OverdraftDetected;

        public void CheckUsage(string clientId, double mbUsed)
        {
            Console.WriteLine($"[Датчик]: Проверяем клиента {clientId}. Потребление: {mbUsed} МБ.");

            if (mbUsed > 1000.0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[Датчик] ВНИМАНИЕ: Зафиксирован перерасход!");
                Console.ResetColor();

                // 2. ЗАПУСК СОБЫТИЯ (Крик на всю программу)
                // ?.Invoke безопасно вызывает событие, только если на него подписался хотя бы кто-то
                OverdraftDetected?.Invoke(this, new TrafficEventArgs(clientId, mbUsed));
            }
        }
    }

    // 3. ПОДПИСЧИК А: Служба отправки SMS
    public class SmsService
    {
        // Метод-обработчик (сигнатура должна строго совпадать с делегатом EventHandler)
        public void OnOverdraft(object? sender, TrafficEventArgs e)
        {
            Console.WriteLine($"[SMS-Служба]: Отправляем SMS клиенту {e.ClientId}: 'Вы превысили лимит в 1 ГБ!'");
        }
    }

    // 4. ПОДПИСЧИК Б: Финансовый Биллинг
    public class BillingSystem
    {
        public void OnOverdraft(object? sender, TrafficEventArgs e)
        {
            Console.WriteLine($"[Биллинг]: Блокируем доступ в интернет для {e.ClientId} до пополнения счета.\n");
        }
    }

    class TrafficProgram
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== СИСТЕМА СОБЫТИЙ ТЕЛЕКОМА ===\n");

            // Создаем издателя
            TrafficSensor sensor = new TrafficSensor();

            // Создаем подписчиков
            SmsService sms = new SmsService();
            BillingSystem billing = new BillingSystem();

            // МАГИЯ ПОДПИСКИ: Связываем объекты через оператор +=
            // Мы подключаем методы к событию датчика
            sensor.OverdraftDetected += sms.OnOverdraft;
            sensor.OverdraftDetected += billing.OnOverdraft;

            // Тест 1: Обычный трафик (Никто не кричит, события нет)
            sensor.CheckUsage("client-777", 150.0);
            Console.WriteLine("-----------------------------------");

            // Тест 2: Большой трафик (Событие срабатывает, подписчики мгновенно просыпаются!)
            sensor.CheckUsage("client-888", 1250.0);

            // Мягкое отключение: СМС-служба решила отписаться от обновлений датчика
            sensor.OverdraftDetected -= sms.OnOverdraft;

            // Тест 3: Снова перерасход, но отработает только Биллинг, СМС промолчит
            Console.WriteLine("--- После отписки SMS-службы ---");
            sensor.CheckUsage("client-999", 2000.0);
        }
    }
}

