// Лабораторна робота № 5. Тема: Одновимірні та двовимірні масиви
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026
// Варіант 9
// Опис програми: мінімум вектора; приведення матриці системи до трикутного вигляду
// Вхід: 8 елементів вектора F, задана величина L
// Вихід: min та індекс; трикутна матриця; кількість рядків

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

    static void Print(double[,] m)
    {
        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++) Console.Write("{0,9:F3}", m[i, j]);
            Console.WriteLine();
        }
    }

    static void Run()
    {
        // ---- Завдання 1: вектор ----
        double[] F = new double[8];
        for (int i = 0; i < F.Length; i++) F[i] = Read("F[" + i + "]");
        int min = 0;
        for (int i = 1; i < F.Length; i++)
            if (F[i] < F[min]) min = i;
        Console.WriteLine("Мінімальний елемент: {0}, індекс: {1}", F[min], min);

        // ---- Завдання 2: матриця системи (останній стовпець — вільні члени) ----
        double[,] m = { { 2, 1, -1, 8 }, { -3, -1, 2, -11 }, { -2, 1, 2, -3 } };
        int rows = m.GetLength(0), cols = m.GetLength(1);
        Console.WriteLine("Матриця системи:"); Print(m);
        for (int k = 0; k < rows; k++)
        {
            int p = k;                                         // рядок з найбільшим |m[i,k]|
            for (int i = k + 1; i < rows; i++) if (Math.Abs(m[i, k]) > Math.Abs(m[p, k])) p = i;
            for (int j = 0; j < cols; j++) { double t = m[k, j]; m[k, j] = m[p, j]; m[p, j] = t; }
            if (Math.Abs(m[k, k]) < 1e-12) continue;
            for (int i = k + 1; i < rows; i++)
            {
                double q = m[i, k] / m[k, k];
                for (int j = k; j < cols; j++) m[i, j] -= q * m[k, j];
            }
        }
        Console.WriteLine("Трикутний вигляд:"); Print(m);
        double L = Read("задану величину L");
        int count = 0;
        for (int i = 0; i < rows; i++)
        {
            double s = 0;
            for (int j = 0; j < cols; j++) s += m[i, j];
            Console.WriteLine("Рядок {0}: середнє = {1:F3}", i + 1, s / cols);
            if (s / cols < L) count++;
        }
        Console.WriteLine("Кількість рядків із середнім, меншим за L: " + count);
    }
}
