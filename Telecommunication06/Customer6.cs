using System;
using System.Diagnostics;
using System.Text;

/*
Расширить возможности компании, добавив наличие у клиента тарифного плана,
в каждом из которых есть тип звонка («городской» и «мобильный»):
 - Повременный: «городской» (5 руб./мин.) и «мобильный» (1 руб./мин.);
 - После10МинутВ2РазаДешевле: после 10 минут звонка на городской номер каждая вторая минута бесплатно; в остальном как Повременный;
 - ПлатиМеньшеДо5Минут: до 5 минут разговора в 2 раза дешевле тарифа Повременный, после - в 2 раза дороже.
Решение:
    Реализация тарификации по модели «включения/делегации».
    Добавить новый класс CallPlan (Тариф):
      - поле name: наименование тарифа;
      -	метод record_call(): выполняет обработку звонка клиента в зависимости от:
         -- типа звонка: «городской» (5 руб./мин.) и «мобильный» (1 руб./мин.);
         -- количества минут разговора.
    Наследники классаCallPlan (прочие тарифы) будут иметь изменять необходимые атрибуты.
 */
namespace Customer
{

    // Шаг 1. Создаем свое специфичное исключение
    // Исключение, если у клиента недостаточно денег для совершения звонка
    public class InsufficientBalanceException : Exception
    {
        // Храним детали внутри ошибки, чтобы их можно было проанализировать в логах
        public decimal CurrentBalance { get; }

        // Конструктор передает понятное сообщение в базовый класс Exception
        public InsufficientBalanceException(decimal currentBalance)
            : base($"Недостаточно средств. На балансе: {currentBalance} руб.")
        {
            CurrentBalance = currentBalance;
        }
    }



    // Абстрактный класс для всех тарифных планов
    abstract class TariffPlan
    {
        public string Name = "Абстрактный тариф";
        public Call CustCall { get; set; }
        public virtual void recordCall(int minutes)
        {
            if (minutes > 1000) throw new ArgumentOutOfRangeException("Выход за пределы");
           // if (minutes < 0) throw new Exception("сбой");
          //  if (minutes < 0) throw new ArgumentException("сбой: минуты <0");
            CustCall.valueCall(minutes);
        }
        public void SetTypeCall(Call typeCall)
        {
            CustCall = typeCall;
        }
    }
    class CallPlanSimple : TariffPlan
    {
        public CallPlanSimple()
        {
            Name = "Простой повременный";
        }
        
        public override void recordCall(int minutes)
        {
            base.recordCall(minutes);
        }
    }
    class CallPlanFree2andMinuteAfter10 : TariffPlan
    {
        private static readonly int StandardMinute = 10;
        private static readonly int CallRate = 2;
        public int BonusMinutes { get; set; }
        public CallPlanFree2andMinuteAfter10()
        {
            Name = "После 10 минут каждая минута в два раза дешевле";
        }

        public override void recordCall(int minutes)
        {
            if (minutes > StandardMinute)
            {
                BonusMinutes = (minutes - StandardMinute) / CallRate;
            }
            else
                BonusMinutes = 0;
            
            base.recordCall(minutes-BonusMinutes);
        }
    }
    class CallPlanTwiceCheaperFirst5Minutes : TariffPlan
    {
        public int LimitCheap { get; private set; }
        public int CheapMinutes { get; set; }
        public int ExpensiveMinutes { get; set; }
        public CallPlanTwiceCheaperFirst5Minutes(int limitCheap)
        {
            Name = "Плати меньше до...";
            LimitCheap = limitCheap;
        }
        public override void recordCall(int minutes)
        {
            if (minutes > LimitCheap)
            {
                CheapMinutes = LimitCheap;
                ExpensiveMinutes = minutes - LimitCheap;
            }
            else
            {
                CheapMinutes = minutes;
                ExpensiveMinutes = 0;
            }
            
            base.recordCall(CheapMinutes / 2 + ExpensiveMinutes * 2);
        }
    }

    class Call
    {
        public char CallType { get; set; }
        public Customer Cust { get; set; }
        public Call(Customer cust, char tc)
        {
            Cust = cust;
            CallType = tc;
        }

        // Шаг 2. Реализуем проверку в методе потенциального виновника сбоя
        public void valueCall(int minutes)
        {
            if  (Cust.Balance < 0)
                throw new InsufficientBalanceException(Cust.Balance);
            if (CallType == 'Г')
                Cust.Balance -= minutes * 5;
            else
            if (CallType == 'М')
                Cust.Balance -= minutes * 1;
        }

    }


    class Customer
    {
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public Call CustCall { get; set; }
        public TariffPlan CustPlan { get; set; }

        public Customer(string name, decimal balance = 100, TariffPlan callPlan = null)
        {
            Name = name;
            Balance = balance;
            if (callPlan == null)
            {
                CustPlan = new CallPlanSimple();
            }
            else
                CustPlan = callPlan;
        }

        public override string ToString() => $"Клиент: {Name} имеет баланс: {Balance}";
        
        public void RecordPayment(decimal amountPaid)
        {
            if (amountPaid > 0)
                Balance += amountPaid;
        }

        public void RecordCall(char callType, int minutes)
        {
            CustCall = new Call(this, callType);
            CustPlan.SetTypeCall(CustCall);
            CustPlan.recordCall(minutes);
        }

        public void ChangeCallPlann(TariffPlan cp)
        {
            CustPlan = cp;
        }
    }

    // Класс активного звонка. Он реализует IDisposable, 
    // потому что удерживает ценный ресурс — линию связи АТС.
    class ActiveCall : IDisposable
    {
        public Customer Cust { get; set; }

        private readonly decimal _pricePerSecond = 0.10m; // 6 рублей в минуту по защищенной линии
        private readonly Stopwatch _timer; // Секундомер для замера реальной длительности звонка
        private bool _isDisposed = false;  // Флаг защищает от повторного вызова Dispose

        public ActiveCall(Customer client)
        {
            Cust = client;

            // 1. ЗАХВАТ РЕСУРСА: Занимаем линию на АТС
            Console.WriteLine($"[ATC]: Линия захвачена. Начат звонок для клиента: {Cust.Name}.");

            // Запускаем таймер, который будет считать реальное время разговора
            _timer = Stopwatch.StartNew();
        }

        // 2. РЕАЛИЗАЦИЯ МЕТОДА DISPOSE (Завершение звонка и очистка ресурсов)
        public void Dispose()
        {
            // Если звонок уже был успешно завершен, ничего не делаем
            if (_isDisposed) return;

            // Останавливаем секундомер
            _timer.Stop();
            long secondsUsed = _timer.ElapsedMilliseconds / 1000;
            if (secondsUsed == 0) secondsUsed = 1; // Округление: минимум 1 секунда разговора

            // Считаем итоговую стоимость
            decimal totalCost = secondsUsed * _pricePerSecond;
            Cust.Balance -= totalCost;

            // 3. ОСВОБОЖДЕНИЕ РЕСУРСА: Возвращаем линию системе
            Console.WriteLine("\n[IDisposable]: Сработал метод Dispose(). Трубка повешена.");
            Console.WriteLine($"[ATC]: Линия связи освобождена. Длительность: {secondsUsed} сек.");
            Console.WriteLine($"[Биллинг]: Списано {totalCost} руб. Текущий баланс {Cust.Name}: {Cust.Balance} руб.");

            // Помечаем, что ресурс очищен
            _isDisposed = true;
        }
    }


      class CustomerTest
      {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Customer Ivan = new Customer("Иван Петров", 500);
            Customer Elena = new Customer("Елена Иванова");
            Ivan.RecordCall('Г', 20);
            Elena.RecordCall('М', 25);

            Console.WriteLine(Ivan);
            Console.WriteLine(Elena);

            CallPlanFree2andMinuteAfter10 cpFree = new CallPlanFree2andMinuteAfter10();
            Customer Petr = new Customer("Петр Иванов", 500, cpFree);
            Petr.RecordCall('Г', 20);
            Console.WriteLine(Petr);

            CallPlanTwiceCheaperFirst5Minutes cpTCFM = new CallPlanTwiceCheaperFirst5Minutes(20);
            Customer Alina = new Customer("Алина Апина", 100, cpTCFM);
            Alina.RecordCall('М', 25);
            Console.WriteLine(Alina);

            Alina.ChangeCallPlann(cpFree);
            Alina.RecordCall('М', 250);
            Console.WriteLine(Alina);


            /* Шаг 3. Перехватываем исключение в блоке try-catch
             * в главном коде программы оборачиваем звонок в безопасный блок try-catch try-catch
             * Если денег не хватит, программа не упадет, а аккуратно обработает эту ситуацию.*/

            try
            {
                // Пытаемся совершить звонок
                //Petr.RecordCall('Г', 2000);
              //  Petr.RecordCall('Г', -2);
                Alina.RecordCall('М', 5);
            }
            catch (InsufficientBalanceException ex) 
            {
                // Ловим именно НАШУ специфичную ошибку
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ОШИБКА БИЛЛИНГА]: {ex.Message}");
              //  throw new Exception(); имитация сбоя
                Console.ResetColor();
            }

            catch (ArgumentException ex) when (Petr.CustCall.CallType != 'Г')
            {
                // Ловим именно НАШУ специфичную ошибку
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ОШИБКА]: {ex.Message}, {ex.GetType().Name}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                // Ловим любые другие непредвиденные технические ошибки
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}; {ex.GetType().Name}");
                Console.ResetColor();
            }
            finally
            {
                // Блок finally выполняется ВСЕГДА, независимо от того, была ошибка или нет
                Console.WriteLine($"\nСессия завершена. Финальный баланс {Alina.Name}: {Alina.Balance} руб.");
            }

            /*
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ЗВOНКАМИ АТС ===\n");

            Customer user = new Customer("Алексей", 100.00m);

            // Оборачиваем звонок в конструкцию using
            using (ActiveCall call = new ActiveCall(user))
            {
                Console.WriteLine("Разговор идет...");

                // Имитируем реальный разговор длиной в 3 секунды
                System.Threading.Thread.Sleep(3000);

                throw new Exception("Критическая ошибка: Потерян сигнал базовой станции.");

                // Код ниже этой строчки никогда не выполнится
                Console.WriteLine("Этот текст мы никогда не увидим.");
                // Даже если прямо здесь в коде случится сбой (например, оборвется связь),
                // программа гарантированно выйдет из блока using и вызовет Dispose().
            }

            // ТРУБКА АВТОМАТИЧЕСКИ ПОВЕШЕНА ЗДЕСЬ
            Console.WriteLine("\n[Программа]: Код идет дальше. Клиент перешел в обычный режим ожидания.");
        */
        }
    }
    
}
