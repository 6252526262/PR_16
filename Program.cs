using System;

namespace Prakticheskaya16
{
    class Microorganisms
    {
        // закрытые поля 
        private string strainName;
        private double initialCount;
        private double growthRate;
        private double hours;
        private double temperature;

        // свойства
        public string StrainName
        {
            get { return strainName; }
            set { strainName = value; }
        }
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
        public double Temperature
        {
            get { return temperature; }
            set { temperature = value; }
        }

           

        // расчёт количества микроорганизмов
        double CalculateCount()
        {
            double result = InitialCount * Math.Pow(GrowthRate, Hours);
            return Math.Round(result, 3);
        }

        // изменение данных
        public void InputInfo(string name, double count, double rate, double timeHours, double temp)
        {
            StrainName = name;
            InitialCount = count;
            GrowthRate = rate;
            Hours = timeHours;
            Temperature = temp;
        }

        // метод для вывода данных
        public void PrintInfo()
        {
            Console.WriteLine();
            Console.WriteLine("Расчёт значений для микроорганизмов");
            Console.WriteLine();
            Console.WriteLine($"Штамм (вид): {StrainName}");
            Console.WriteLine($"Температура среды (°C): {Temperature}");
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
            while (repeat == "да" || repeat == "lf")
            {
                Console.WriteLine("===ПРАКТИЧЕСКАЯ 16===\n");
                Console.WriteLine("Здравствуйте.");
                Console.WriteLine();
                try
                {
                    Console.Write("Введите название штамма микроорганизмов: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                        throw new FormatException("Вы ввели некорректное значение!");

                    Console.Write("Введите начальное количество микроорганизмов: ");
                    if (!double.TryParse(Console.ReadLine(), out double count) || count < 0)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Console.Write("Введите коэффициент роста за час: ");
                    if (!double.TryParse(Console.ReadLine(), out double rate) || rate <= 0)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Console.Write("Введите время в часах: ");
                    if (!double.TryParse(Console.ReadLine(), out double timeHours) || timeHours < 0)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Console.Write("Введите температуру среды (°C): ");
                    if (!double.TryParse(Console.ReadLine(), out double temp) || temp < -273.15)
                        throw new FormatException("Вы ввели некорректное значение!");

                    Microorganisms microbes = new Microorganisms(name, count, rate, timeHours, temp);
                    microbes.PrintInfo();

                    // Демонстрация изменения данных через InputInfo
                    Console.WriteLine("Демонстрация изменения данных");
                    microbes.InputInfo("Lactobacillus", 500, 1.8, 6, 37.5);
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