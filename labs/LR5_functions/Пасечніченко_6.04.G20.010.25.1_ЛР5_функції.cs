// Додаткові бали. Лабораторна робота № 5 з використанням функцій (методів)
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026
// Варіант 9
// Завдання 1: знайти мінімальний елемент вектора F з 8 елементів і його індекс.
// Завдання 2: привести матрицю системи до трикутного вигляду і порахувати рядки,
//             середнє арифметичне яких менше за задану величину L.

using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Дата виконання: " + DateTime.Now.ToString("dd.MM.yyyy"));

        // Завдання 1
        double[] F = ReadVector("F", 8);
        int min = IndexOfMin(F);
        Console.WriteLine("Мінімальний елемент: {0}, індекс: {1}", F[min], min);

        // Завдання 2 (останній стовпець — вільні члени)
        double[,] m = { { 2, 1, -1, 8 }, { -3, -1, 2, -11 }, { -2, 1, 2, -3 } };
        Console.WriteLine("Матриця системи:");
        PrintMatrix(m);
        ToTriangular(m);
        Console.WriteLine("Трикутний вигляд:");
        PrintMatrix(m);
        double L = ReadNumber("задану величину L");
        int count = CountRowsBelow(m, L);
        Console.WriteLine("Кількість рядків із середнім, меншим за L: " + count);

        if (!Console.IsInputRedirected)
        {
            Console.WriteLine();
            Console.Write("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }

    // Зчитує дійсне число; при помилці просить ввести ще раз. Приймає і крапку, і кому.
    static double ReadNumber(string name)
    {
        while (true)
        {
            Console.Write("Введіть " + name + ": ");
            string s = Console.ReadLine();
            if (Console.IsInputRedirected) Console.WriteLine(s);
            double value;
            if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return value;
            Console.WriteLine("Помилка: потрібно ввести число.");
        }
    }

    // Зчитує вектор із n елементів, використовуючи ReadNumber для кожного.
    static double[] ReadVector(string name, int n)
    {
        double[] v = new double[n];
        for (int i = 0; i < n; i++) v[i] = ReadNumber(name + "[" + i + "]");
        return v;
    }

    // Повертає індекс мінімального елемента масиву.
    static int IndexOfMin(double[] v)
    {
        int min = 0;
        for (int i = 1; i < v.Length; i++)
            if (v[i] < v[min]) min = i;
        return min;
    }

    // Виводить матрицю на екран.
    static void PrintMatrix(double[,] m)
    {
        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++) Console.Write("{0,9:F3}", m[i, j]);
            Console.WriteLine();
        }
    }

    // Міняє місцями два рядки матриці.
    static void SwapRows(double[,] m, int a, int b)
    {
        for (int j = 0; j < m.GetLength(1); j++)
        {
            double t = m[a, j]; m[a, j] = m[b, j]; m[b, j] = t;
        }
    }

    // Повертає номер рядка (від k і нижче) з найбільшим за модулем елементом у стовпці k.
    static int PivotRow(double[,] m, int k)
    {
        int p = k;
        for (int i = k + 1; i < m.GetLength(0); i++)
            if (Math.Abs(m[i, k]) > Math.Abs(m[p, k])) p = i;
        return p;
    }

    // Приводить матрицю до трикутного вигляду методом Гауса (з вибором головного елемента).
    // Масив передається за посиланням, тому зміни видно в Main.
    static void ToTriangular(double[,] m)
    {
        int rows = m.GetLength(0), cols = m.GetLength(1);
        for (int k = 0; k < rows; k++)
        {
            SwapRows(m, k, PivotRow(m, k));
            if (Math.Abs(m[k, k]) < 1e-12) continue;
            for (int i = k + 1; i < rows; i++)
            {
                double q = m[i, k] / m[k, k];
                for (int j = k; j < cols; j++) m[i, j] -= q * m[k, j];
            }
        }
    }

    // Повертає середнє арифметичне рядка i.
    static double RowAverage(double[,] m, int i)
    {
        double s = 0;
        for (int j = 0; j < m.GetLength(1); j++) s += m[i, j];
        return s / m.GetLength(1);
    }

    // Рахує рядки, середнє яких менше за L, і виводить середнє кожного рядка.
    static int CountRowsBelow(double[,] m, double L)
    {
        int count = 0;
        for (int i = 0; i < m.GetLength(0); i++)
        {
            double avg = RowAverage(m, i);
            Console.WriteLine("Рядок {0}: середнє = {1:F3}", i + 1, avg);
            if (avg < L) count++;
        }
        return count;
    }
}
