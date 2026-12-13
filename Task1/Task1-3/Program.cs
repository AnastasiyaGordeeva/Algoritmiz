using System;

namespace Task_1_3
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            const double g = 9.81;

            double mass = GetNumber("Введите массу мешка m (кг) = ");

            double gravity = GetGravityForce(g, mass);
            double weight = GetWeight(g, mass);

            Console.WriteLine($"Сила тяжести F = {gravity} Н");
            Console.WriteLine($"Вес мешка P = {weight} Н");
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
        /// Вычисляет силу тяжести F = m*g.
        /// </summary>
        /// <param name="g">Ускорение свободного падения, м/с^2.</param>
        /// <param name="mass">Масса тела, кг.</param>
        /// <returns>Сила тяжести, Н.</returns>
        static double GetGravityForce(double g, double mass)
        {
            return mass * g;
        }

        /// <summary>
        /// Вычисляет вес тела, покоящегося на горизонтальной опоре P = m*g
        /// (вес равен силе тяжести по модулю).
        /// </summary>
        /// <param name="g">Ускорение свободного падения, м/с^2.</param>
        /// <param name="mass">Масса тела, кг.</param>
        /// <returns>Вес тела, Н.</returns>
        static double GetWeight(double g, double mass)
        {
            return mass * g;
        }
    }
}