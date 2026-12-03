// Лабораторна робота № 3. Тема: Розгалужені обчислювальні процеси (if, if else)
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026
// Варіант 9
// Опис програми: обчислення F за трьома гілками двома способами
// Вхід: a, b, c, x
// Вихід: F

using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;               // кирилиця в консолі
        Console.WriteLine("Дата виконання: " + DateTime.Now.ToString("dd.MM.yyyy"));
        Run();
        if (!Console.IsInputRedirected)                       // вікно не закривається одразу
        {
            Console.WriteLine();
            Console.Write("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }

    // Введення дійсного числа; приймає і крапку, і кому
    static double Read(string name)
    {
        Console.Write("Введіть " + name + ": ");
        string s = Console.ReadLine();
        if (Console.IsInputRedirected) Console.WriteLine(s);
        return double.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture);
    }

    static void Run()
    {
        double a = Read("a"), b = Read("b"), c = Read("c"), x = Read("x");
        Console.WriteLine("Ви ввели a = {0}, b = {1}, c = {2}, x = {3}", a, b, c, x);

        // Спосіб 1: повний оператор if else
        double f1;
        if (x < 0 && b != 0) f1 = a - x / (10 + b);
        else if (x > 0 && b == 0) f1 = (x - a) / (x - c);
        else f1 = 3 * x + 2 / c;

        // Спосіб 2: скорочений оператор if
        double f2 = 3 * x + 2 / c;                 // «в інших випадках»
        if (x < 0 && b != 0) f2 = a - x / (10 + b);
        if (x > 0 && b == 0) f2 = (x - a) / (x - c);

        Console.WriteLine("if else: F = {0:F4}", f1);
        Console.WriteLine("if:      F = {0:F4}", f2);
    }
}
