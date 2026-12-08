using System.Diagnostics;
using System.Text;

namespace PhoneCompanyCustomer
{
    public class GeometricProgress
    {
        public double start;
        private readonly double mult;

        public GeometricProgress(double start, double mult)
        {
            this.start = start;
            this.mult = mult;
        }

        public double[] GetGeometricSeq(int count)
        {
            double[] result = new double[count];
            result[0] = start++;
            for (int i = 1; i < count; i++)
            {
                result[i] = result[i - 1] * mult;
            }
            return result;
        }
    }
    internal class MyProgram
    {
        public static double[] GetGeometricSeq(double start, double mult, int count)
        {
            double[] result = new double[count];
            result[0] = start;
            for (int i = 1; i < count; i++)
            {
                result[i] = result[i - 1] * mult;
            }
            return result;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            double[] arr = GetGeometricSeq(2, 3, 5);
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }

            GeometricProgress geometricProgress = new GeometricProgress(2, 3);
         //   geometricProgress.mult = 23;
           
            double[] arr2 = geometricProgress.GetGeometricSeq(5);
            foreach (var item in arr2)
            {
                Console.WriteLine(item);
            }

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
        static void Main2(string[] args)
        {
            int couterMass = 12;
            Console.WriteLine("Hello, World!" + couterMass);

        }
    }
}
