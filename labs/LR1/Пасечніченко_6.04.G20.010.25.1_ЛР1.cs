// Лабораторна робота № 1. Тема: Інтегроване середовище системи програмування Visual Studio .NET
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026

using System;
using System.Text;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;   // щоб кирилиця виводилась правильно
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Пасечніченко Владислав");                     // прізвище та ім'я
        Console.WriteLine("Today is " + DateTime.Now.ToString("dd.MM.yyyy")); // дата виконання
        Console.ReadKey();                         // вікно не закривається, доки не натиснути клавішу
    }
}
