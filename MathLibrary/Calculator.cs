using System;

namespace MathLibrary
{
    public static class Calculator
    {
        // Погрешность для сравнения вещественных чисел
        private const double Epsilon = 1e-10;

        // Максимально допустимое значение для факториала в типе long
        private const int MaxFactorialArgument = 20;

        public static double Add(double a, double b)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));
            ValidateDivisor(b);
            return a / b;
        }

        public static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;

            if (number == 2)
                return true;

            if (number % 2 == 0)
                return false;

            int maxDivisor = (int)Math.Sqrt(number);

            for (int divisor = 3; divisor <= maxDivisor; divisor += 2)
            {
                if (number % divisor == 0)
                    return false;
            }

            return true;
        }

        public static double Power(double number, double exponent)
        {
            ValidateFinite(number, nameof(number));
            ValidateFinite(exponent, nameof(exponent));

            if (Math.Abs(number) < Epsilon && exponent < 0)
                throw new ArgumentException("Нельзя возводить ноль в отрицательную степень.");

            return Math.Pow(number, exponent);
        }

        public static long Factorial(int n)
        {
            ValidateFactorialArgument(n);

            long factorial = 1;

            for (int multiplier = 2; multiplier <= n; multiplier++)
            {
                factorial *= multiplier;
            }

            return factorial;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));
            ValidateFinite(c, nameof(c));
            ValidateQuadraticCoefficient(a);

            x1 = null;
            x2 = null;

            double discriminant = b * b - 4 * a * c;

            if (discriminant < -Epsilon)
                throw new InvalidOperationException("Квадратное уравнение не имеет действительных корней, потому что дискриминант меньше нуля.");

            double denominator = 2 * a;

            if (Math.Abs(discriminant) < Epsilon)
            {
                x1 = -b / denominator;
                x2 = x1;
                return true;
            }

            double discriminantRoot = Math.Sqrt(discriminant);

            x1 = (-b + discriminantRoot) / denominator;
            x2 = (-b - discriminantRoot) / denominator;

            return true;
        }

        // Новые методы для ветки extended-math

        public static double CircleArea(double radius)
        {
            ValidateFinite(radius, nameof(radius));

            if (radius < 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Радиус не может быть отрицательным.");

            return Math.PI * radius * radius;
        }

        public static double CelsiusToFahrenheit(double celsius)
        {
            ValidateFinite(celsius, nameof(celsius));
            return celsius * 9 / 5 + 32;
        }

        public static double FahrenheitToCelsius(double fahrenheit)
        {
            ValidateFinite(fahrenheit, nameof(fahrenheit));
            return (fahrenheit - 32) * 5 / 9;
        }

        public static double Hypotenuse(double a, double b)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));

            if (a < 0 || b < 0)
                throw new ArgumentOutOfRangeException("Катеты не могут быть отрицательными.");

            return Math.Sqrt(a * a + b * b);
        }

        private static void ValidateFinite(double value, string paramName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException("Аргумент должен быть конечным числом.", paramName);
        }

        private static void ValidateDivisor(double divisor)
        {
            if (Math.Abs(divisor) < Epsilon)
                throw new DivideByZeroException("Деление на ноль невозможно. Делитель должен быть отличен от нуля.");
        }

        private static void ValidateFactorialArgument(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Факториал определен только для неотрицательных целых чисел.");

            if (n > MaxFactorialArgument)
                throw new ArgumentOutOfRangeException(nameof(n), $"Слишком большое значение. Для типа long допустим факториал только до {MaxFactorialArgument}.");
        }

        private static void ValidateQuadraticCoefficient(double a)
        {
            if (Math.Abs(a) < Epsilon)
                throw new ArgumentException("Коэффициент a не может быть равен 0, иначе уравнение не является квадратным.", nameof(a));
        }
    }
}