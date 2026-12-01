using System.Text;

namespace PhoneCompanyCustomer
{
    internal class MyProgram
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("введите новый баланс");
            int couterMass = 100;

            bool isCorrect = int.TryParse(Console.ReadLine(), out int balance);

            if (isCorrect)
            {
                couterMass += balance;
            }
            else
            {
                Console.WriteLine("введено не число");
            }
             
            Console.WriteLine("Hello, вот что получилось! " + couterMass);
            
            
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
