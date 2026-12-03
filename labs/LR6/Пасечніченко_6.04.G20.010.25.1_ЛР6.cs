// Лабораторна робота № 6. Тема: Обробка текстових даних
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026
// Варіант 9
// Опис програми: мінімальна кількість перших символів, за якими розрізняються слова тексту
// Вхід: рядок тексту
// Вихід: мінімальна кількість символів n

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
        Console.Write("Введіть текст: ");
        string text = Console.ReadLine();
        if (Console.IsInputRedirected) Console.WriteLine(text);
        string[] words = text.ToLower().Split(new char[] { ' ', ',', '.', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);

        var list = new System.Collections.Generic.List<string>();
        int max = 0;
        foreach (string w in words)
        {
            if (!list.Contains(w)) list.Add(w);          // однакові слова не розрізняються
            if (w.Length > max) max = w.Length;
        }
        for (int n = 1; n <= max; n++)
        {
            var prefixes = new System.Collections.Generic.HashSet<string>();
            foreach (string w in list) prefixes.Add(w.Substring(0, Math.Min(n, w.Length)));
            if (prefixes.Count == list.Count)
            {
                Console.WriteLine("Мінімальна кількість перших символів: " + n);
                return;
            }
        }
        Console.WriteLine("У тексті немає слів");
    }
}
