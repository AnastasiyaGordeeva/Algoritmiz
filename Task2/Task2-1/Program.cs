using System;

namespace Task_2_1
{
    /// <summary>
    /// Фигура, для которой выполняется расчёт.
    /// </summary>
    internal enum ShapeType
    {
        /// <summary>Прямоугольный треугольник по двум катетам.</summary>
        RightTriangle = 1,

        /// <summary>Квадрат по стороне.</summary>
        Square = 2
    }

    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            ShapeType shape = ReadShape();

            switch (shape)
            {
                case ShapeType.RightTriangle:
                    {
                        double a = ReadPositive("Введите катет a = ");
                        double b = ReadPositive("Введите катет b = ");

                        double perimeter = GetTrianglePerimeter(a, b);
                        double area = GetTriangleArea(a, b);

                        Console.WriteLine($"Периметр треугольника = {perimeter}");
                        Console.WriteLine($"Площадь треугольника = {area}");
                        break;
                    }
                case ShapeType.Square:
                    {
                        double side = ReadPositive("Введите сторону a = ");

                        double area = GetSquareArea(side);
                        double perimeter = GetSquarePerimeter(side);

                        Console.WriteLine($"Площадь квадрата = {area}");
                        Console.WriteLine($"Периметр квадрата = {perimeter}");
                        break;
                    }
                default:
                    Fail("неизвестная фигура.");
                    break;
            }
        }

        /// <summary>
        /// Завершает программу с сообщением об ошибке.
        /// </summary>
        /// <param name="message">Текст сообщения об ошибке.</param>
        static void Fail(string message)
        {
            Console.WriteLine($"Ошибка: {message}");
            Environment.Exit(1);
        }

        /// <summary>
        /// Запрашивает вещественное число. При некорректном вводе завершает программу.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Корректное конечное вещественное число.</returns>
        static double ReadDouble(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!double.TryParse(input, out double value) || !double.IsFinite(value))
            {
                Fail("нужно ввести число.");
            }

            return value;
        }

        /// <summary>
        /// Запрашивает положительное вещественное число (длину).
        /// При некорректном вводе завершает программу.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Положительное вещественное число.</returns>
        static double ReadPositive(string message)
        {
            double value = ReadDouble(message);

            if (value <= 0)
            {
                Fail("длина должна быть больше нуля.");
            }

            return value;
        }

        /// <summary>
        /// Предлагает выбрать фигуру и возвращает выбор пользователя.
        /// При некорректном вводе завершает программу.
        /// </summary>
        /// <returns>Выбранная фигура.</returns>
        static ShapeType ReadShape()
        {
            Console.WriteLine("Выберите фигуру:");
            Console.WriteLine($"{(int)ShapeType.RightTriangle} - прямоугольный треугольник (по катетам)");
            Console.WriteLine($"{(int)ShapeType.Square} - квадрат (по стороне)");
            Console.Write("Ваш выбор = ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice) || !Enum.IsDefined(typeof(ShapeType), choice))
            {
                Fail("такого пункта нет.");
            }

            return (ShapeType)choice;
        }

        /// <summary>
        /// Вычисляет периметр прямоугольного треугольника по катетам
        /// P = a + b + sqrt(a^2 + b^2).
        /// </summary>
        /// <param name="a">Первый катет.</param>
        /// <param name="b">Второй катет.</param>
        /// <returns>Периметр.</returns>
        static double GetTrianglePerimeter(double a, double b)
        {
            double hypotenuse = Math.Sqrt(a * a + b * b);

            return a + b + hypotenuse;
        }

        /// <summary>
        /// Вычисляет площадь прямоугольного треугольника по катетам S = a*b/2.
        /// </summary>
        /// <param name="a">Первый катет.</param>
        /// <param name="b">Второй катет.</param>
        /// <returns>Площадь.</returns>
        static double GetTriangleArea(double a, double b)
        {
            return a * b / 2;
        }

        /// <summary>
        /// Вычисляет площадь квадрата S = a^2.
        /// </summary>
        /// <param name="side">Сторона квадрата.</param>
        /// <returns>Площадь.</returns>
        static double GetSquareArea(double side)
        {
            return side * side;
        }

        /// <summary>
        /// Вычисляет периметр квадрата P = 4*a.
        /// </summary>
        /// <param name="side">Сторона квадрата.</param>
        /// <returns>Периметр.</returns>
        static double GetSquarePerimeter(double side)
        {
            return 4 * side;
        }
    }
}