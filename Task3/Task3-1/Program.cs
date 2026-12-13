using System;

namespace Task_3_1
{
    internal static class Program
    {
        /// <summary>
        /// Коэффициент a из условия варианта 5.
        /// </summary>
        const double A = 3;

        /// <summary>
        /// Коэффициент b из условия варианта 5.
        /// </summary>
        const double B = 2;

        /// <summary>
        /// Коэффициент c из условия варианта 5.
        /// </summary>
        const double C = 1;

        /// <summary>
        /// Допуск при сравнении с нулём (знаменатель) и при сравнении с правой границей.
        /// </summary>
        const double Epsilon = 1e-9;

        /// <summary>
        /// Точка входа в программу. Табулирует функцию
        /// y = (3/7 * a * sin(x) + b) / (|x^3| + c * sqrt(x^2 - 1)) на отрезке [left, right].
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double left = GetDouble("Введите левую границу отрезка left = ");
            double right = GetDouble("Введите правую границу отрезка right = ");

            CheckRange(left, right);

            double step = GetPositiveNumber("Введите шаг step = ");

            Iterate(left, right, step);
        }

        /// <summary>
        /// Проверяет, что левая граница строго меньше правой.
        /// При нарушении выводит сообщение об ошибке и завершает программу.
        /// </summary>
        /// <param name="left">Левая граница отрезка.</param>
        /// <param name="right">Правая граница отрезка.</param>
        static void CheckRange(double left, double right)
        {
            if (left >= right)
            {
                Console.WriteLine("Ошибка: левая граница должна быть меньше правой.");
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// Перебирает точки x от left до right с шагом step и выводит таблицу значений функции.
        /// Если функция в точке не определена, вместо y печатается «Нет значения».
        /// Точка вычисляется как left + i * step, чтобы погрешность не накапливалась.
        /// </summary>
        /// <param name="left">Левая граница отрезка.</param>
        /// <param name="right">Правая граница отрезка.</param>
        /// <param name="step">Шаг табулирования (положительный).</param>
        static void Iterate(double left, double right, double step)
        {
            Console.WriteLine();
            Console.WriteLine($"{"x",12} | {"y",16}");
            Console.WriteLine(new string('-', 31));

            double limit = right + Epsilon * Math.Max(1.0, Math.Abs(right));

            for (long i = 0; ; i++)
            {
                double x = left + i * step;

                if (x > limit)
                {
                    break;
                }

                if (IsExist(x))
                {
                    double y = GetResult(x);
                    Console.WriteLine($"{x,12:F4} | {y,16:F6}");
                }
                else
                {
                    Console.WriteLine($"{x,12:F4} | {"Нет значения",16}");
                }
            }
        }

        /// <summary>
        /// Запрашивает вещественное число, пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Корректное конечное вещественное число.</returns>
        static double GetDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double value) && double.IsFinite(value))
                {
                    return value;
                }

                Console.WriteLine("Ошибка: нужно ввести число. Повторите ввод.");
            }
        }

        /// <summary>
        /// Запрашивает строго положительное вещественное число, пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Положительное вещественное число.</returns>
        static double GetPositiveNumber(string message)
        {
            while (true)
            {
                double result = GetDouble(message);

                if (result > 0)
                {
                    return result;
                }

                Console.WriteLine("Ошибка: число должно быть больше нуля. Повторите ввод.");
            }
        }

        /// <summary>
        /// Проверяет, определена ли функция в точке x:
        /// подкоренное выражение x^2 - 1 неотрицательно и знаменатель
        /// |x^3| + c * sqrt(x^2 - 1) не равен нулю.
        /// </summary>
        /// <param name="x">Значение аргумента.</param>
        /// <returns>true, если значение функции существует.</returns>
        static bool IsExist(double x)
        {
            double radicand = x * x - 1;

            if (radicand < 0)
            {
                return false;
            }

            double denominator = Math.Abs(x * x * x) + C * Math.Sqrt(radicand);

            return Math.Abs(denominator) > Epsilon;
        }

        /// <summary>
        /// Вычисляет y = (3/7 * a * sin(x) + b) / (|x^3| + c * sqrt(x^2 - 1)).
        /// Предполагается, что в точке x функция определена (см. <see cref="IsExist"/>).
        /// </summary>
        /// <param name="x">Значение аргумента.</param>
        /// <returns>Значение функции.</returns>
        static double GetResult(double x)
        {
            double numerator = 3.0 / 7.0 * A * Math.Sin(x) + B;
            double denominator = Math.Abs(x * x * x) + C * Math.Sqrt(x * x - 1);

            return numerator / denominator;
        }
    }
}