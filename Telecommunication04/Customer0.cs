using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer
{
    class Customer
    {
        public string Name { get; set; }
        public double Balance { get; private set; }

        public Customer(string name, double balance = 100)
        {
            Name = name;
            Balance = balance;
        }

        public override string ToString() => $"Клиент: {Name} имеет баланс: {Balance}";
        
        public void RecordPayment(double amountPaid)
        {
            if (amountPaid > 0)
                Balance += amountPaid;
        }

        public void RecordCall(char callType, int minutes)
        {
            if (callType == 'Г')
                Balance -= minutes * 5;
            else
                if (callType == 'М')
                    Balance -= minutes * 1;
        }
    }

    class Telecommunication
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            // имя и баланс счета
            string name = "Иван Петров";
            double balance = 100;
            // действие клиента
            char callType = 'Г';
            int minutes = 1;

            // изменение баланса в зависимости от типа звонка и длительности разговора
            balance -= minutes * 5;
            /*
             Обрабатываются звонки клиента в зависимости 
             * от типа звонка: «городской» (5 руб./мин.) и «мобильный» (1 руб./мин.), 
             * а также количества минут разговора
             */
            //if (callType == 'Г')
            //    balance -= minutes * 5;
            //else
            //    if (callType == 'М')
            //        balance -= minutes * 1;

            // вывод результата
            Console.WriteLine("Клиент: {0} имеет баланс: {1}", name, balance);

            // Выполняется пополнение баланса 
            double amountPaid = 10;
           // if (amountPaid > 0)
                balance += amountPaid;

            // вывод результата
            Console.WriteLine($"Клиент: {name} имеет баланс: {balance}");

            /*
             Задание. Добавьте реализацию запроса данных о клиенте и его действиях с клавиатуры
             * Console.ReadLine()
             */




            //Customer Ivan = new Customer("Иван Петров", 500);
            //Customer Elena = new Customer("Елена Иванова");
            //Ivan.RecordCall('Г', 12);
            //Elena.RecordCall('М', 25);

            //Console.WriteLine(Ivan);
            //Console.WriteLine(Elena);

        }
    }
}
