using System.ComponentModel.Design;

namespace Calculator
{
    internal class Program
    {
        static int ReadInt()
        {
            String input = Console.ReadLine();
            int temp = int.Parse(input);

            return temp;
        }

        static double ReadDouble()
        {
            String input = Console.ReadLine();
            double temp = double.Parse(input);

            return temp;
        }

        private static double Calculate(int input)
        {
            double t1;
            double t2;

            switch (input)
            {
                case 1:
                    Console.WriteLine("Wprowadź pierwszą liczbe");
                    t1 = ReadDouble();
                    Console.WriteLine("Wprowadź drugą liczbe");
                    t2 = ReadDouble();
                    return t1 + t2;
                case 2:
                    Console.WriteLine("Wprowadź pierwszą liczbe");
                    t1 = ReadDouble();
                    Console.WriteLine("Wprowadź drugą liczbe");
                    t2 = ReadDouble();
                    return t1 - t2;
                case 3:
                    Console.WriteLine("Wprowadź pierwszą liczbe");
                    t1 = ReadDouble();
                    Console.WriteLine("Wprowadź drugą liczbe");
                    t2 = ReadDouble();
                    return t1 * t2;
                case 4:
                    Console.WriteLine("Wprowadź pierwszą liczbe");
                    t1 = ReadDouble();
                    Console.WriteLine("Wprowadź drugą liczbe");
                    t2 = ReadDouble();
                    return t1 / t2;
                case 5:
                    Console.WriteLine("******************");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Wrong number");
                    break;
            }
            return 0;
        }
            static void menu()
            {
                Console.WriteLine("Wybierz akcje: ");
                Console.WriteLine("1. dodawanie");
                Console.WriteLine("2. odejmowanie");
                Console.WriteLine("3. mnożenie");
                Console.WriteLine("4. dzielenie");
                Console.WriteLine("5. zakończenie");

                int input = ReadInt();
                Console.WriteLine("Wynik to: " + Calculate(input));
            }

            static void Main(string[] args)
            {
                Console.WriteLine("*****CALCULATOR*****");
                while (true)
                {
                    menu();
                }
            }
        }
    }
