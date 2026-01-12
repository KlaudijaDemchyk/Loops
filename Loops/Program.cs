using System.Text;

namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;


            while (true)
            {
                Console.WriteLine("\nОберіть завдання:");
                Console.WriteLine("1 - Середній заробіток");
                Console.WriteLine("2 - Графік із зірочок");
                Console.WriteLine("3 - Генерація простих чисел");
                Console.WriteLine("4 - Послідовність Фібоначчі");
                Console.WriteLine("5 - Оплата праці за день");
                Console.WriteLine("6 - Таблиця множення");
                Console.WriteLine("7 - Перевірка числа на простоту");
                Console.WriteLine("0 - Вихід");

                Console.Write("Ваш вибір: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: AverageSalary(); break;
                    case 2: StarChart(); break;
                    case 3: GeneratePrimes(); break;
                    case 4: Fibonacci(); break;
                    case 5: DailyPayment(); break;
                    case 6: MultiplicationTable(); break;
                    case 7: CheckPrime(); break;
                    case 0: return;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
        }
        static void AverageSalary()
        {
            Console.Write("Кількість працівників: ");
            int count = int.Parse(Console.ReadLine());

            double sum = 0;

            for (int i = 0; i <= count; i++)
            {
                Console.WriteLine($"Зарплата працівника {i}:");
                sum += double.Parse(Console.ReadLine());
            }
            Console.WriteLine($"Середній заробіток: {sum / count}");
        }

        static void StarChart()
        {
            Console.Write("Кількість рядків: ");
            int rows = int.Parse(Console.ReadLine());

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

        }

        static void GeneratePrimes()
        {
            Console.Write("Введіть число N: ");
            int n = int.Parse(Console.ReadLine());

            if (n >= 2)
            {
                Console.WriteLine("2 ");
            }

            for (int i = 3; i <= n; i += 2)
            {
                bool isPrime = true;
                for (int j = 3; j * j <= i; j += 2)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    Console.WriteLine(i + " ");
                }
            }
        }

        static void Fibonacci()
        {
            Console.Write("Кількість чисел:");
            int n = int.Parse(Console.ReadLine());

            int a = 0, b = 1;
            for (int i = 0; i < n; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
            Console.WriteLine();
        }

        static void DailyPayment()
        {
            Console.Write("Кількість годин: ");
            int hours = int.Parse(Console.ReadLine());

            Console.Write("Годинна ставка: ");
            double rate = double.Parse(Console.ReadLine());

            Console.WriteLine($"Оплата за день: {hours * rate}");
        }

        static void MultiplicationTable()
        {
            Console.Write("Введіть число: ");
            int n= int.Parse(Console.ReadLine());

            for (int i = 0;i <=10; i++)
            {
                Console.WriteLine($"{n} x {i} = {n * i}");
            }
        }

        static void CheckPrime()
        {
            Console.Write("Введіть число: ");
            int n = int.Parse(Console.ReadLine());

            bool isPrime = true;

            if (n < 2)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 2; i * i <= n; i++)
                {
                    if (n % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }

            if (isPrime)
                Console.WriteLine("Число є простим");
            else
                Console.WriteLine("Число НЕ є простим");
        }
    }
    
}
