using System;

namespace Task_2_3
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double a = ReadPositive("Введите размер коробки a = ");
            double b = ReadPositive("Введите размер коробки b = ");
            double c = ReadPositive("Введите размер коробки c = ");
            double r = ReadPositive("Введите размер посылки r = ");
            double s = ReadPositive("Введите размер посылки s = ");
            double t = ReadPositive("Введите размер посылки t = ");

            int orientation = FindOrientation(a, b, c, r, s, t);

            if (orientation == 0)
            {
                Console.WriteLine("Коробка не помещается в посылку.");
            }
            else
            {
                Console.WriteLine($"Коробка помещается в посылку (ориентация {orientation} из 6).");
            }
        }

        /// <summary>
        /// Запрашивает положительное вещественное число (размер).
        /// При некорректном вводе завершает программу.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Положительное конечное вещественное число.</returns>
        static double ReadPositive(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!double.TryParse(input, out double value) || !double.IsFinite(value))
            {
                Console.WriteLine("Ошибка: нужно ввести число.");
                Environment.Exit(1);
            }
            else if (value <= 0)
            {
                Console.WriteLine("Ошибка: размер должен быть больше нуля.");
                Environment.Exit(1);
            }

            return value;
        }

        /// <summary>
        /// Проверяет, помещается ли коробка в посылку при заданном порядке сторон
        /// (каждая сторона коробки должна быть не больше соответствующей стороны посылки).
        /// </summary>
        /// <param name="x">Размер коробки вдоль первой стороны посылки.</param>
        /// <param name="y">Размер коробки вдоль второй стороны посылки.</param>
        /// <param name="z">Размер коробки вдоль третьей стороны посылки.</param>
        /// <param name="r">Первая сторона посылки.</param>
        /// <param name="s">Вторая сторона посылки.</param>
        /// <param name="t">Третья сторона посылки.</param>
        /// <returns>true, если коробка помещается в такой ориентации.</returns>
        static bool Fits(double x, double y, double z, double r, double s, double t)
        {
            return x <= r && y <= s && z <= t;
        }

        /// <summary>
        /// Перебирает все 6 ориентаций коробки (перестановки сторон a, b, c)
        /// и ищет первую, при которой она помещается в посылку.
        /// «Углом» (под наклоном) коробку укладывать нельзя.
        /// </summary>
        /// <param name="a">Первый размер коробки.</param>
        /// <param name="b">Второй размер коробки.</param>
        /// <param name="c">Третий размер коробки.</param>
        /// <param name="r">Первый размер посылки.</param>
        /// <param name="s">Второй размер посылки.</param>
        /// <param name="t">Третий размер посылки.</param>
        /// <returns>Номер подходящей ориентации (1–6) или 0, если коробка не помещается.</returns>
        static int FindOrientation(double a, double b, double c, double r, double s, double t)
        {
            if (Fits(a, b, c, r, s, t))
            {
                return 1;
            }
            else if (Fits(a, c, b, r, s, t))
            {
                return 2;
            }
            else if (Fits(b, a, c, r, s, t))
            {
                return 3;
            }
            else if (Fits(b, c, a, r, s, t))
            {
                return 4;
            }
            else if (Fits(c, a, b, r, s, t))
            {
                return 5;
            }
            else if (Fits(c, b, a, r, s, t))
            {
                return 6;
            }
            else
            {
                return 0;
            }
        }
    }
}