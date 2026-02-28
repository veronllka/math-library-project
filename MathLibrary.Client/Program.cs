using MathLibrary;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Демонстрация работы библиотеки MathLibrary");
Console.WriteLine(new string('=', 50));
Console.WriteLine();

Console.WriteLine("1. Арифметические операции");
Console.WriteLine($"10 + 4 = {Calculator.Add(10, 4)}");
Console.WriteLine($"10 - 4 = {Calculator.Subtract(10, 4)}");
Console.WriteLine($"10 * 4 = {Calculator.Multiply(10, 4)}");
Console.WriteLine($"10 / 4 = {Calculator.Divide(10, 4)}");
Console.WriteLine();

Console.WriteLine("2. Возведение в степень");
Console.WriteLine($"2 ^ 3 = {Calculator.Power(2, 3)}");
Console.WriteLine();

Console.WriteLine("3. Факториал");
Console.WriteLine($"5! = {Calculator.Factorial(5)}");
Console.WriteLine();

Console.WriteLine("4. Проверка простых чисел");
int[] numbers = { 1, 2, 3, 4, 17, 25, 97 };

foreach (int number in numbers)
{
    Console.WriteLine($"Число {number}: простое? -> {Calculator.IsPrime(number)}");
}
Console.WriteLine();

Console.WriteLine("5. Решение квадратного уравнения");
double? x1, x2;
bool hasRoots = Calculator.SolveQuadratic(1, -3, 2, out x1, out x2);

if (hasRoots)
{
    Console.WriteLine("Уравнение x² - 3x + 2 = 0");
    Console.WriteLine($"x1 = {x1}, x2 = {x2}");
}
Console.WriteLine();

Console.WriteLine("6. Демонстрация обработки ошибок");

try
{
    Calculator.Divide(10, 0);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при делении: {ex.Message}");
}

try
{
    Calculator.Factorial(-1);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при вычислении факториала: {ex.Message}");
}

try
{
    Calculator.Factorial(25);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при большом факториале: {ex.Message}");
}

try
{
    Calculator.SolveQuadratic(0, 2, 1, out _, out _);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при решении квадратного уравнения (a = 0): {ex.Message}");
}

try
{
    Calculator.SolveQuadratic(1, 0, 5, out _, out _);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при отрицательном дискриминанте: {ex.Message}");
}

try
{
    Calculator.Power(0, -2);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при возведении в степень: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("7. Расширенные математические функции");
Console.WriteLine($"Площадь круга с радиусом 5 = {Calculator.CircleArea(5):F2}");
Console.WriteLine($"25 °C = {Calculator.CelsiusToFahrenheit(25):F2} °F");
Console.WriteLine($"77 °F = {Calculator.FahrenheitToCelsius(77):F2} °C");
Console.WriteLine($"Гипотенуза для катетов 3 и 4 = {Calculator.Hypotenuse(3, 4):F2}");

Console.WriteLine();
Console.WriteLine("Проверка завершена.");