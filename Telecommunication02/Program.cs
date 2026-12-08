using System.Text;

namespace Telecommunication01
{
    public enum callType
    {
        City,
        Mobile
    }

    public struct Customer
    {
        public string name;
        public double balance;
        public callType callTypeCust;

        // возможность себя отобразить строкой
        public override readonly string ToString()  => $"Клиент: {name} имеет баланс: {balance} и тип звонка: {callTypeCust}";
        //{
        //    return $"Клиент: {name} имеет баланс: {balance} и тип звонка: {callTypeCust}";
        //}

    }

    public class RecordWork
    {
        public static double RecordCall(callType cp, int minutes, double balance)
        {
            // if и меняем баланс
            double rate = (cp == callType.City) ? 2 : 5;
            double cost = minutes * rate;

            if (balance >= cost)
            {
                balance -= cost;
            }
            return balance;
        }

        public static void RecordCall(callType cp, int minutes, ref double balance, out string name)
        {
            // if и меняем баланс 
            //return balance;
            double rate = (cp == callType.City) ? 2 : 5;
           balance -= minutes * 5;
            name = "polo";
        }

        public static void ApplyCallLimit(/*ref*/ int[] minutesHistory, int maxLimit)
        {
            // 1. заходим по адресу ссылки и меняем данные внутри 
            // Эти изменения НАПРЯМУЮ отразятся на оригинальном массиве в методе Main!
            for (int i = 0; i < minutesHistory.Length; i++)
            {
                if (minutesHistory[i] > maxLimit)
                {
                    minutesHistory[i] = maxLimit;
                }
            }

            // 2. попытались перезаписать саму ссылку новым массивом.
            // Локальный указатель minutesHistory перепишется, но оригинальный массив в Main останется нетронутым.
            minutesHistory = new int[] { 1, 2, 3 };
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // имя и баланс счета
         //   string name;
            double balance = 100;

            Customer cust;
            cust.name = "Другой Иван Петров";
            cust.balance = 250;
            cust.callTypeCust = callType.City;

            // действие клиента
            // char callType = 'Г';
            // callType callTypeCust = callType.Sity;
            int minutes = 1;

            // изменение баланса в зависимости от типа звонка и длительности разговора
            balance -= minutes * 5;
            cust.balance -= minutes * 8;
            // вызов метода
            cust.balance = RecordWork.RecordCall(cust.callTypeCust, minutes, cust.balance);
            RecordWork.RecordCall(cust.callTypeCust, minutes, ref cust.balance, out string name);

            // вывод результата
            Console.WriteLine("Клиент: {0} имеет баланс: {1}", name, balance);

            // Выполняется пополнение баланса 
            double amountPaid = 10;
            balance += amountPaid;
            cust.balance += amountPaid;

            // вывод результата
            Console.WriteLine($"Клиент: {name} имеет баланс: {balance}");

            Console.WriteLine("Hello, telecommunication!");

            // вывод результата клиента как объекта
            Console.WriteLine($"Клиент: {cust.name} имеет баланс: {cust.balance}");
            Console.WriteLine(cust);

            // передача массива как параметра в метод
            // Исходный архив звонков абонента, выделенный в куче (Heap)
            int[] userCalls = { 5, 12, 3, 25, 8 };

            Console.WriteLine("Состояние архива ДО вызова метода:");
            Console.WriteLine(string.Join(", ", userCalls)); // Вывод: 5, 12, 3, 25, 8

            // Передаем массив БЕЗ модификатора ref (по значению)
            RecordWork.ApplyCallLimit( /*ref*/ userCalls, 10);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nСостояние архива ПОСЛЕ вызова метода:");
            Console.WriteLine(string.Join(", ", userCalls)); // Вывод будет: 5, 10, 3, 10, 8
            // если передать с ref то вывод будет 1, 2, 3

            Console.ResetColor(); 
            
        }
    }
}
