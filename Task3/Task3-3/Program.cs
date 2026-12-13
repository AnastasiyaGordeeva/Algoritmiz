using System;

namespace Task_3_3
{
    internal static class Program
    {
        /// <summary>
        /// Максимально допустимое n (ограничение нужно, чтобы вычисление не занимало много времени).
        /// </summary>
        const int MaxN = 100_000_000;

        /// <summary>
        /// Точка входа в программу. Вычисляет сумму S = 1 + 1/4 + 1/9 + ... + 1/n^2.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            int n = ReadN($"Введите натуральное n (1..{MaxN}) = ");

            double sum = GetSum(n);

            Console.WriteLine($"S = 1 + 1/4 + ... + 1/{(long)n * n} = {sum}");
        }

        /// <summary>
        /// Запрашивает натуральное число n в диапазоне от 1 до MaxN, пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Корректное значение n.</returns>
        static int ReadN(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int n))
                {
                    Console.WriteLine("Ошибка: нужно ввести целое число. Повторите ввод.");
                }
                else if (n < 1 || n > MaxN)
                {
                    Console.WriteLine($"Ошибка: n должно быть от 1 до {MaxN}. Повторите ввод.");
                }
                else
                {
                    return n;
                }
            }
        }

        /// <summary>
        /// Вычисляет сумму S = 1 + 1/4 + 1/9 + ... + 1/n^2 в цикле for.
        /// </summary>
        /// <param name="n">Количество слагаемых (n >= 1).</param>
        /// <returns>Значение суммы.</returns>
        static double GetSum(int n)
        {
            double sum = 0;

            for (int i = 1; i <= n; i++)
            {
                double term = 1.0 / ((double)i * i);
                sum += term;
            }

            return sum;
        }
    }
}
