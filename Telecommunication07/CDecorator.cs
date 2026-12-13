using System.Text;

namespace Telecommunication07
{
        // 1. ЕДИНЫЙ ИНТЕРФЕЙС (Розетка для звонка)
        // Наследуем IDisposable, чтобы любой звонок или его обертка гарантированно сбрасывали линию АТС
        public interface ICallConnection : IDisposable
        {
            void Start();
            decimal CalculateFinalCost(long seconds);
        }

        // 2. БАЗОВЫЙ ОБЪЕКТ (Чистый стандартный звонок по секундам)
        public class StandardCall : ICallConnection
        {
            private readonly string _clientName;
            private readonly decimal _pricePerSecond = 0.10m; // 6 рублей в минуту

            public StandardCall(string clientName) => _clientName = clientName;

            public void Start() => Console.WriteLine($"[ATC]: Линия захвачена. Начат базовый звонок для {_clientName}.");

            public decimal CalculateFinalCost(long seconds)
            {
                decimal cost = seconds * _pricePerSecond;
                Console.WriteLine($"[Базовый тариф]: За {seconds} сек. начислено {cost} руб.");
                return cost;
            }

            public void Dispose() => Console.WriteLine("[ATC]: Линия связи АТС успешно освобождена.");
        }

        // 3. АБСТРАКТНЫЙ БАЗОВЫЙ ДЕКОРАТОР
        // Он притворяется звонком (реализует ICallConnection) и через КОМПОЗИЦИЮ хранит звонок внутри
        public abstract class CallDecorator : ICallConnection
        {
            protected readonly ICallConnection _wrappedCall;

            protected CallDecorator(ICallConnection call) => _wrappedCall = call;

            // По умолчанию просто перенаправляем команды внутреннему объекту
            public virtual void Start() => _wrappedCall.Start();
            public virtual decimal CalculateFinalCost(long seconds) => _wrappedCall.CalculateFinalCost(seconds);
            public virtual void Dispose() => _wrappedCall.Dispose(); // Передаем Dispose по цепочке внутрь матрёшки
        }

        // 4. КОНКРЕТНЫЙ ДЕКОРАТОР "РОУМИНГ" (Умножает стоимость)
        public class RoamingDecorator : CallDecorator
        {
            public RoamingDecorator(ICallConnection call) : base(call) { }

            public override void Start()
            {
                base.Start();
                Console.WriteLine("[Опция Роуминг]: Включена тарификация в путешествиях.");
            }

            public override decimal CalculateFinalCost(long seconds)
            {
                // Сначала считаем то, что внутри матрешки, а потом умножаем на коэффициент роуминга
                decimal baseCost = base.CalculateFinalCost(seconds);
                decimal roamingCost = baseCost * 2; // Наценка 200%
                Console.WriteLine($"[Опция Роуминг]: Добавлена наценка за роуминг: +{roamingCost} руб.");
                return baseCost + roamingCost;
            }
        }

        // 5. КОНКРЕТНЫЙ ДЕКОРАТОР "ЗАПИСЬ РАЗГОВОРА" (Добавляет фиксированную цену за услугу)
        public class RecordingDecorator : CallDecorator
        {
            private readonly decimal _recordingFee = 5.00m; // 5 рублей за сам факт записи

            public RecordingDecorator(ICallConnection call) : base(call) { }

            public override void Start()
            {
                base.Start();
                Console.WriteLine("[Опция Запись]: Включен диктофон. Разговор записывается на сервер.");
            }

            public override decimal CalculateFinalCost(long seconds)
            {
                decimal currentCost = base.CalculateFinalCost(seconds);
                Console.WriteLine($"[Опция Запись]: Добавлена фиксированная плата за хранение аудио: +{_recordingFee} руб.");
                return currentCost + _recordingFee;
            }
        }

        class CDecorator
        {
            static void Main()
            {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ТАРИФАМИ (ДЕКОРАТОР) ===\n");

                // Сценарий 1: Обычный местный звонок без опций
                Console.WriteLine("--- Сценарий 1: Простой звонок ---");
                using (ICallConnection localCall = new StandardCall("Алексей"))
                {
                    localCall.Start();
                    Thread.Sleep(2000); // Поговорил 2 секунды
                    Console.WriteLine($"\nИтого к оплате: {localCall.CalculateFinalCost(2)} руб.");
                }

                // Сценарий 2: Клиент поехал за границу и включил запись разговора ради безопасности
                Console.WriteLine("\n--- Сценарий 2: Звонок в Роуминге + Запись разговора ---");

                // Собираем матрёшку динамически прямо в using!
                // Запись обернута вокруг Роуминга, который обернут вокруг Стандартного звонка
                using (ICallConnection travelCall = new RecordingDecorator(
                                                        new RoamingDecorator(
                                                            new StandardCall("Иван")
                                                        )
                                                     ))
                {
                    travelCall.Start();
                    Thread.Sleep(2000); // Разговор длился 2 секунды

                    Console.WriteLine("\n--- Подсчет стоимости при завершении ---");
                    decimal finalBill = travelCall.CalculateFinalCost(2);
                    Console.WriteLine($"Итого к оплате за сложный звонок: {finalBill} руб.");
                } // Метод Dispose() вызовется у RecordingDecorator, передастся в RoamingDecorator 
                  // и дойдет до StandardCall, который окончательно освободит линию АТС!
            }
        }
    }


