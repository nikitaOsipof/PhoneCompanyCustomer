using System.Text;

namespace PhoneCompanyCustomer
{
    internal class MyProgram
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("введите новый баланс");
            decimal couterMass = 100;

            bool isCorrect = decimal.TryParse(Console.ReadLine(), out decimal balance);

            if (isCorrect)
            {
                couterMass += balance;
            }
            else
            {
                Console.WriteLine("введено не число");
            }
             
            Console.WriteLine("Hello, вот что получилось! " + couterMass);

            // Работа с логическим типом и его преобразованием
            int f1 = Convert.ToInt32(11 + 2 < 4) * 5 + 12;
            // Вместо Convert пишем чистые выражения:
            int f2 = (11 + 2 < 4) ? (1 * 5 + 12) : (0 * 5 + 12);

            Console.WriteLine($"вот что получилось {f1} ! {f2}");
        }
    }

    internal class MyProgramNew
    {
        static void Main(string[] args)
        {
            int couterMass = 12;
            Console.WriteLine("Hello, World!" + couterMass);

        }
    }
}
