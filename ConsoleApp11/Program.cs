
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Шаг 1: Считываем количество пациентов
        int n = int.Parse(Console.ReadLine());
        List<string> patients = new List<string>();

        // Считываем номера талончиков пациентов
        for (int i = 0; i < n; i++)
        {
            patients.Add(Console.ReadLine());
        }

        // Шаг 2: Считываем количество работающих окон
        int m = int.Parse(Console.ReadLine());

        // Шаг 3: Распределяем пациентов по окнам
        for (int i = 0; i < Math.Min(n, m); i++)
        {
            Console.WriteLine($"Клиент {patients[i]} --> Окно {i + 1}");
        }

        // Шаг 4: Обрабатываем случаи, когда пациентов больше, чем окон
        if (n > m)
        {
            // Пациенты, которые не поместились в окна, остаются ждать
            for (int i = m; i < n; i++)
            {
                Console.WriteLine($"Клиент {patients[i]} остается ждать");
            }
        }
        // Шаг 5: Обрабатываем случаи, когда окон больше, чем пациентов
        else if (m > n)
        {
            // Оставшиеся окна свободны
            for (int i = n + 1; i <= m; i++)
            {
                Console.WriteLine($"Окно {i} свободно");
            }
        }
    }
}







