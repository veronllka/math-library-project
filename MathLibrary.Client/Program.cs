using MathLibrary;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Демонстрация работы MathLibrary.dll");
Console.WriteLine(new string('=', 40));
Console.WriteLine();

Console.WriteLine("Арифметические операции");
Console.WriteLine($"Сложение: 10 + 4 = {Calculator.Add(10, 4)}");
Console.WriteLine($"Вычитание: 10 - 4 = {Calculator.Subtract(10, 4)}");
Console.WriteLine($"Умножение: 10 * 4 = {Calculator.Multiply(10, 4)}");
Console.WriteLine($"Деление: 10 / 4 = {Calculator.Divide(10, 4)}");
Console.WriteLine();

Console.WriteLine("Обработка исключений");
try
{
    Calculator.Divide(10, 0);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при делении на ноль: {ex.GetType().Name}");
    Console.WriteLine($"Сообщение: {ex.Message}");
}
Console.WriteLine();

try
{
    Calculator.Factorial(-3);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при вычислении факториала: {ex.GetType().Name}");
    Console.WriteLine($"Сообщение: {ex.Message}");
}
Console.WriteLine();

Console.WriteLine("Проверка чисел на простоту");
int[] numbers = { 1, 2, 3, 4, 17, 25, 97 };

foreach (int number in numbers)
{
    Console.WriteLine($"Число {number} является простым? -> {Calculator.IsPrime(number)}");
}
Console.WriteLine();

Console.WriteLine("Дополнительные методы");
Console.WriteLine($"2 ^ 5 = {Calculator.Power(2, 5)}");
Console.WriteLine($"Факториал 5 = {Calculator.Factorial(5)}");

double? x1, x2;
bool hasRoots = Calculator.SolveQuadratic(1, -5, 6, out x1, out x2);

if (hasRoots)
{
    Console.WriteLine($"Корни уравнения x² - 5x + 6 = 0: x1 = {x1}, x2 = {x2}");
}
else
{
    Console.WriteLine("Уравнение не имеет действительных корней.");
}

Console.WriteLine();
Console.WriteLine("Проверка завершена.");