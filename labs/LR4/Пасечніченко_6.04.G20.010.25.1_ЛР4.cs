// Лабораторна робота № 4. Тема: Циклічні обчислювальні процеси
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026
// Варіант 9
// Опис програми: табулювання y(x) циклами for, while, do while
// Вхід: немає (межі та крок задані)
// Вихід: таблиця x, y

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

    // Функція за варіантом 9
    static double Y(double x)
    {
        if (x < 0) return 1 + Math.Cos(x);
        if (x == 0) return x;
        return Math.Log(Math.Abs(Math.Sin(x)));
    }

    static void Run()
    {
        Console.WriteLine("Цикл for");
        for (int x = -10; x <= 10; x += 2) Console.WriteLine("x = {0,4}   y = {1,9:F4}", x, Y(x));

        Console.WriteLine("Цикл while");
        int i = -10;
        while (i <= 10) { Console.WriteLine("x = {0,4}   y = {1,9:F4}", i, Y(i)); i += 2; }

        Console.WriteLine("Цикл do while");
        int k = -10;
        do { Console.WriteLine("x = {0,4}   y = {1,9:F4}", k, Y(k)); k += 2; } while (k <= 10);
    }
}
