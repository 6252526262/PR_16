
//*********************************************************************************************
//*практическая работа №16 варииант 8                                                         *
//*Выполнил Тарасов Александр группа 2ИСПд                                                    *
//*задание составить программу в которой описан класс микроорганизмы                          *
//*********************************************************************************************
using System;
namespace Prakticheskaya16
{
    class Microorganisms
    {
        // закрытые поля 
        private double initialCount;
        private double growthRate;
        private double hours;

        //  свойства
        public double InitialCount
        {
            get { return initialCount; }
            set { initialCount = value; }
        }
        public double GrowthRate
        {
            get { return growthRate; }
            set { growthRate = value; }
        }
        public double Hours
        {
            get { return hours; }
            set { hours = value; }
        }

        // параметризованный конструктор
        public Microorganisms(double initialCount, double growthRate, double hours)
        {
            InitialCount = initialCount;
            GrowthRate = growthRate;
            Hours = hours;
        }

        // закрытый метод класса, расчёт количества микроорганизмов
        double CalculateCount()
        {
            double result = InitialCount * Math.Pow(GrowthRate, Hours);
            return Math.Round(result, 3);
        }

        // метод для изменения данных
        public void InputInfo(double count, double rate, double timeHours)
        {
            InitialCount = count;
            GrowthRate = rate;
            Hours = timeHours;
        }

        // метод для вывода данных
        public void PrintInfo()
        {
            Console.WriteLine();
            Console.WriteLine("Расчёт значений для микроорганизмов");
            Console.WriteLine();
            Console.WriteLine($"Начальное количество: {InitialCount}");
            Console.WriteLine($"Коэффициент роста за час: {GrowthRate}");
            Console.WriteLine($"Время (часов): {Hours}");
            Console.WriteLine();
            Console.WriteLine($"Количество микроорганизмов: {CalculateCount()}");
            Console.WriteLine();
        }
    }

    class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            Console.WriteLine($"{ex.Message}");
            Console.WriteLine();
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.Title = "Практическая работа № 16.";

            string repeat = "да";
            while (repeat == "да" || repeat == "д")
            {
                Console.WriteLine("Здравствуйте.");
                Console.WriteLine();
                try
                {
                    Console.Write("Введите начальное количество микроорганизмов: ");
                    if (!double.TryParse(Console.ReadLine(), out double count) || count < 0)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Console.Write("Введите коэффициент роста за час: ");
                    if (!double.TryParse(Console.ReadLine(), out double rate) || rate <= 0)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Console.Write("Введите время в часах: ");
                    if (!double.TryParse(Console.ReadLine(), out double timeHours) || timeHours < 0)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Microorganisms microbes = new Microorganisms(count, rate, timeHours);
                    microbes.PrintInfo();
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                Console.Write("Повторить выполнение программы? (да/нет): ");
                repeat = Console.ReadLine().ToLower();
                Console.WriteLine();
            }

            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}