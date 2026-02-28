using System;

namespace MathLibrary
{
    public static class Calculator
    {
        private const double Epsilon = 1e-10;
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

            if (Math.Abs(b) < Epsilon)
                throw new DivideByZeroException("Деление на ноль невозможно. Делитель должен быть отличен от нуля.");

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

            int limit = (int)Math.Sqrt(number);

            for (int i = 3; i <= limit; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        public static double Power(double number, double power)
        {
            ValidateFinite(number, nameof(number));
            ValidateFinite(power, nameof(power));

            if (Math.Abs(number) < Epsilon && power < 0)
                throw new ArgumentException("Нельзя возводить ноль в отрицательную степень.");

            return Math.Pow(number, power);
        }

        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Факториал определен только для неотрицательных целых чисел.");

            if (n > MaxFactorialArgument)
                throw new ArgumentOutOfRangeException(nameof(n), $"Слишком большое значение. Для типа long допустим факториал только до {MaxFactorialArgument}.");

            long result = 1;

            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }

            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            ValidateFinite(a, nameof(a));
            ValidateFinite(b, nameof(b));
            ValidateFinite(c, nameof(c));

            x1 = null;
            x2 = null;

            if (Math.Abs(a) < Epsilon)
                throw new ArgumentException("Коэффициент a не может быть равен 0, иначе уравнение не является квадратным.", nameof(a));

            double discriminant = b * b - 4 * a * c;

            if (discriminant < -Epsilon)
                throw new InvalidOperationException("Квадратное уравнение не имеет действительных корней, потому что дискриминант меньше нуля.");

            if (Math.Abs(discriminant) < Epsilon)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }

            double sqrtDiscriminant = Math.Sqrt(discriminant);
            double denominator = 2 * a;

            x1 = (-b + sqrtDiscriminant) / denominator;
            x2 = (-b - sqrtDiscriminant) / denominator;

            return true;
        }

        private static void ValidateFinite(double value, string paramName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException("Аргумент должен быть конечным числом.", paramName);
        }
    }
}