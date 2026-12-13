using System;

namespace Task_1_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double edge = GetNumber("Введите длину ребра куба a = ");

            double faceArea = GetFaceArea(edge);
            double surfaceArea = GetSurfaceArea(edge);
            double volume = GetVolume(edge);

            Console.WriteLine($"Площадь грани = {faceArea}");
            Console.WriteLine($"Площадь полной поверхности = {surfaceArea}");
            Console.WriteLine($"Объём = {volume}");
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
        /// Вычисляет площадь грани куба S = a^2.
        /// </summary>
        /// <param name="edge">Длина ребра куба.</param>
        /// <returns>Площадь одной грани.</returns>
        static double GetFaceArea(double edge)
        {
            return edge * edge;
        }

        /// <summary>
        /// Вычисляет площадь полной поверхности куба S = 6*a^2.
        /// </summary>
        /// <param name="edge">Длина ребра куба.</param>
        /// <returns>Площадь полной поверхности.</returns>
        static double GetSurfaceArea(double edge)
        {
            return 6 * GetFaceArea(edge);
        }

        /// <summary>
        /// Вычисляет объём куба V = a^3.
        /// </summary>
        /// <param name="edge">Длина ребра куба.</param>
        /// <returns>Объём.</returns>
        static double GetVolume(double edge)
        {
            return edge * edge * edge;
        }
    }
}