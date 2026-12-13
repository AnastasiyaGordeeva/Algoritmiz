using System;

namespace Task_1_1
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            const double a = 3;
            const double b = 2;
            const double c = 1;

            double x = GetNumber("Введите x = ");

            double y = GetResult(a, b, c, x);

            Console.WriteLine($"x = {x}; y = {y}");
        }

        /// <summary>
        /// Получает число.
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Число, введенное с клавиатуры.</returns>
        static double GetNumber(string message = "")
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            return double.Parse(input ?? string.Empty);
        }

        /// <summary>
        /// Получает расчёт функции
        /// y = (5/2)*a*sqrt(|x|) + b*ln(|x^2 - 1| + 1) + c*cos(x).
        /// </summary>
        /// <param name="a">Константа a.</param>
        /// <param name="b">Константа b.</param>
        /// <param name="c">Константа c.</param>
        /// <param name="x">Переменная x.</param>
        /// <returns>Значение функции.</returns>
        static double GetResult(double a, double b, double c, double x)
        {
            return 5.0 / 2.0 * a * Math.Sqrt(Math.Abs(x))
                 + b * Math.Log(Math.Abs(x * x - 1) + 1)
                 + c * Math.Cos(x);
        }
    }
}