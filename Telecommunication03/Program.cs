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
        public override readonly string ToString() => $"Клиент: {name} имеет баланс: {balance} и тип звонка: {callTypeCust}";
    }

    public class RecordWork
    {
        // Статическое поле только для чтения. Память выделяется один раз.
        // Доступно внутри всех статических методов класса.
        private static readonly double StandardMinuteRate = 5.0;
        private static readonly double CityCallRate = 2.0;

        /// <summary>
        /// Обрабатывется звонки клиента и уменьшается баланс
        /// </summary>
        /// <param name="cp">Тип звонка</param>
        /// <param name="minutes">Тип звонка</param>
        /// <param name="balance">Тип звонка</param>
        public static double RecordCall(callType cp, int minutes, double balance)
        {
            // if и меняем баланс
            // Использование статического поля вместо "магического числа"
            double rate = (cp == callType.City) ? CityCallRate : StandardMinuteRate;
            double cost = minutes * rate;

            if (balance >= cost)
            {
                balance -= cost;
            }
            return balance;
        }
        /// <summary>
        /// Обрабатывется звонки клиента и уменьшается баланс, но он передается по ссылке
        /// </summary>
        /// <param name="callType">Тип звонка</param>
        public static void RecordCall(callType cp, int minutes, ref double balance, out string name)
        {
            // if и меняем баланс 
            //return balance;
            double rate = (cp == callType.City) ? CityCallRate : StandardMinuteRate;
            balance -= minutes * StandardMinuteRate;
            name = "polo";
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
        }
    }
}
