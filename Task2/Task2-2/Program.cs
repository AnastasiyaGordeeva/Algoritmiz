using System;

namespace Task_2_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            int number = ReadInt("Введите целое число = ");

            int sign = GetSign(number);

            Console.WriteLine($"Знак числа {number}: {sign}");
        }

        /// <summary>
        /// Запрашивает у пользователя целое число. При некорректном вводе завершает программу.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Корректное целое число.</returns>
        static int ReadInt(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int value))
            {
                Console.WriteLine("Ошибка: нужно ввести целое число.");
                Environment.Exit(1);
            }

            return value;
        }

        /// <summary>
        /// Определяет знак числа с помощью if-else.
        /// </summary>
        /// <param name="number">Проверяемое число.</param>
        /// <returns>1, если число положительное; -1, если отрицательное; 0, если равно нулю.</returns>
        static int GetSign(int number)
        {
            if (number > 0)
            {
                return 1;
            }
            else if (number < 0)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }
    }
}