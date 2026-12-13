using System;

namespace Task_3_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу. Вводит целые числа, пока не встретится чётное,
        /// и выводит количество нечётных среди введённых чисел.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            int oddCount = 0;
            int number;

            do
            {
                number = ReadInt("Введите целое число = ");

                if (!IsEven(number))
                {
                    oddCount++;
                }
            }
            while (!IsEven(number));

            Console.WriteLine($"Встретилось чётное число {number}, ввод окончен.");
            Console.WriteLine($"Количество нечётных среди введённых = {oddCount}");
        }

        /// <summary>
        /// Запрашивает целое число, пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Корректное целое число.</returns>
        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Ошибка: нужно ввести целое число. Повторите ввод.");
            }
        }

        /// <summary>
        /// Проверяет, является ли число чётным (ноль считается чётным).
        /// </summary>
        /// <param name="number">Проверяемое число.</param>
        /// <returns>true, если число чётное.</returns>
        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }
    }
}
