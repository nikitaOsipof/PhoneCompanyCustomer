using System.Collections;
using System.Dynamic;
using System.Text;

namespace Telecommunication01
{

    public enum CallType
    {
        Сity,
        Mobile
    }

    public struct Customer
    {
        public string name;
        public double balance;
        public CallType callTypeCust;
        
    }

    // Запись: профиль Клиента 
    public record struct CustomerProfile(string Name, CallType CallTypeCust, decimal Balance);



    internal class Program
    {
        // Метод примет ЛЮБУЮ коллекцию: массив, список List, или хэш-сет
        public static decimal CalculateTotalTraffic(IEnumerable<CustomerProfile> sessions)
        {
            decimal total = 0;
            // Цикл foreach работает, так как sessions гарантирует контракт IEnumerable
            foreach (var session in sessions)
            {
                total += session.Balance;
            }
            return total;
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            //  int nk;
            // имя и баланс счета
            string name = "Иван Петров";
            double balance = 100;

            Customer cust = new();
            cust.name = "Другой Иван Петров";
            cust.balance = 250;
            cust.callTypeCust = CallType.Сity;

            // действие клиента
            // char callType = 'Г';
            // callType callTypeCust = callType.Sity;
            int minutes = 1;

            // изменение баланса в зависимости от типа звонка и длительности разговора
            NewMethod1(ref balance, minutes, out int nk);
            cust.balance -= minutes * 8;

            // вывод результата
            Console.WriteLine("Клиент: {0} имеет баланс: {1}", name, balance);

            // Выполняется пополнение баланса 
            double amountPaid = 10;
            balance = NewMethod(amountPaid);
            cust.balance += amountPaid;

            // вывод результата
            Console.WriteLine($"Клиент: {name} имеет баланс: {balance}");

            Console.WriteLine("Hello, telecommunication!");

            // вывод результата клиента как объекта
            Console.WriteLine($"Клиент: {cust.name} имеет баланс: {cust.balance}");

            CustomerProfile user = new CustomerProfile("Иванов Иван Иванович", CallType.Сity, 550.00m);
            CustomerProfile user2 = new CustomerProfile("Петров Петр Иванович", CallType.Mobile, 50.00m);

            Console.WriteLine(user);

            user.Balance += 10;
            Console.WriteLine(user);

            // работа с универсальными коллекциями
            CustomerProfile[] users = { user, user2 };
            decimal res = CalculateTotalTraffic(users);
            Console.WriteLine($"Суммарный баланс клиентов: {res}");

            ArrayList arrayList = [12, "56", user]; // упаковка = преобразование значимого типа к ссылке

            List<CustomerProfile> usersL = new List<CustomerProfile>();
            usersL.AddRange(user, user2);
            usersL.Remove(user);
       
            Console.WriteLine($"И снова Суммарный баланс клиентов: {CalculateTotalTraffic(usersL)}");
            Console.WriteLine($"{usersL.Count}");
            Console.WriteLine($"{usersL.Capacity}");

            // работа с переключателем
            CallType tariff = CallType.Сity;
            // switch стоит справа от знака равенства!
            decimal price = tariff switch
            {
                CallType.Сity => 5.0m,
                CallType.Mobile => 1.0m,
                _ => 0.0m               // Знак '_' — это дефолтный вариант (default)
            };

            Console.WriteLine($"Цена вашего тарифа: {price} руб.");

        }

        private static void NewMethod1(ref double balance, int minutes, out int nk)
        {
            balance -= ++minutes * 5;
            nk = 101;

        }

        private static double NewMethod(double amountPaid)
        {
            return amountPaid * 25;
        }
    }
}
