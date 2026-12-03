// Лабораторна робота № 2. Тема: Лінійні обчислювальні процеси
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026
// Варіант 9
// Опис програми: обчислення z1 і z2 за двома тотожними формулами
// Вхід: кути a, b (рад)
// Вихід: z1, z2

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
        double a = Read("a (рад)");
        double b = Read("b (рад)");
        double z1 = Math.Pow(Math.Cos(a) - Math.Cos(b), 2) - Math.Pow(Math.Sin(a) - Math.Sin(b), 2);
        double z2 = -4 * Math.Pow(Math.Sin((a - b) / 2), 2) * Math.Cos(a + b);
        Console.WriteLine("z1 = {0:F6}", z1);
        Console.WriteLine("z2 = {0:F6}", z2);
        Console.WriteLine(Math.Abs(z1 - z2) < 1e-9 ? "Результати збігаються" : "Результати різні!");
    }
}
