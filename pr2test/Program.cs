using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("Выберите задание:");
            Console.WriteLine("1 - Решение квадратного уравнения");
            Console.WriteLine("2 - Поиск вхождений подстроки");
            Console.WriteLine("3 - Наименьшее положительное в массиве (Вариант 4)");
            Console.WriteLine("0 - Выход");
            Console.WriteLine("=================================");

            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SolveQuadraticEquation();
                    break;
                case "2":
                    CountSubstringOccurrences();
                    break;
                case "3":
                    FindMinPositiveInArray();
                    break;
                case "0":
                    Console.WriteLine("Выход из программы...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор! Попробуйте снова.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    // Задание 1: Решение квадратного уравнения
    static void SolveQuadraticEquation()
    {
        Console.WriteLine("\n=== Решение квадратного уравнения ax² + bx + c = 0 ===");
        Console.WriteLine("Введите коэффициенты a, b, c:");

        try
        {
            Console.Write("a = ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("b = ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("c = ");
            double c = double.Parse(Console.ReadLine());

            SolveQuadraticEquationInternal(a, b, c);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введите числовые значения для коэффициентов.");
        }
    }

    static void SolveQuadraticEquationInternal(double a, double b, double c)
    {
        // Проверка на неразрешимое уравнение
        if (a == 0 && b == 0 && c == 0)
        {
            Console.WriteLine("Уравнение неразрешимо: 0 = 0 - бесконечное множество решений");
            return;
        }

        if (a == 0 && b == 0 && c != 0)
        {
            Console.WriteLine($"Уравнение неразрешимо: {c} = 0 - нет решений");
            return;
        }

        // Случай линейного уравнения (неквадратное)
        if (a == 0 && b != 0)
        {
            double x = -c / b;
            Console.WriteLine($"Уравнение линейное. Корень: x = {x:F2}");
            return;
        }

        // Вычисление дискриминанта для квадратного уравнения
        double discriminant = b * b - 4 * a * c;

        if (discriminant > 0)
        {
            // Два вещественных корня
            double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
            double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
            Console.WriteLine($"Два вещественных корня: x1 = {x1:F2}, x2 = {x2:F2}");
        }
        else if (discriminant == 0)
        {
            // Один вещественный корень
            double x = -b / (2 * a);
            Console.WriteLine($"Один вещественный корень: x = {x:F2}");
        }
        else
        {
            // Комплексные корни
            double realPart = -b / (2 * a);
            double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
            Console.WriteLine($"Два комплексных корня: " +
                            $"x1 = {realPart:F2} + {imaginaryPart:F2}i, " +
                            $"x2 = {realPart:F2} - {imaginaryPart:F2}i");
        }
    }

    // Задание 2: Поиск вхождений подстроки
    static void CountSubstringOccurrences()
    {
        Console.WriteLine("\n=== Подсчет вхождений второй строки в первую ===");

        Console.Write("Введите первую строку: ");
        string str1 = Console.ReadLine();

        Console.Write("Введите вторую строку: ");
        string str2 = Console.ReadLine();

        int count = CountSubstringOccurrencesInternal(str1, str2);
        Console.WriteLine($"Число вхождений: {count}");
    }

    static int CountSubstringOccurrencesInternal(string str1, string str2)
    {
        if (string.IsNullOrEmpty(str1) || string.IsNullOrEmpty(str2))
            return 0;

        if (str2.Length > str1.Length)
            return 0;

        int count = 0;
        for (int i = 0; i <= str1.Length - str2.Length; i++)
        {
            bool found = true;
            for (int j = 0; j < str2.Length; j++)
            {
                if (str1[i + j] != str2[j])
                {
                    found = false;
                    break;
                }
            }
            if (found)
                count++;
        }
        return count;
    }

    // Задание 3: Вариант 4 - Наименьшее положительное в массиве
    static void FindMinPositiveInArray()
    {
        Console.WriteLine("\n=== Наименьшее положительное в массиве (Вариант 4) ===");
        Console.WriteLine("Определение наименьшего положительного числа в массиве");

        try
        {
            Console.Write("Введите размер массива N: ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Ошибка: Размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = new int[n];

            Console.WriteLine($"Введите {n} целых чисел:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"A[{i + 1}] = ");
                array[i] = int.Parse(Console.ReadLine());
            }

            FindMinPositiveInArrayInternal(array);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введите корректные целые числа.");
        }
    }

    static void FindMinPositiveInArrayInternal(int[] array)
    {
        int minPositive = int.MaxValue;
        bool hasPositive = false;

        Console.WriteLine("\nИсходный массив:");
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write($"{array[i]} ");
        }
        Console.WriteLine();

        // Поиск наименьшего положительного числа
        foreach (int num in array)
        {
            if (num > 0 && num < minPositive)
            {
                minPositive = num;
                hasPositive = true;
            }
        }

        Console.WriteLine("\nРезультаты:");
        if (hasPositive)
        {
            Console.WriteLine($"Наименьшее положительное число: {minPositive}");
        }
        else
        {
            Console.WriteLine("В массиве нет положительных чисел");
        }

        // Дополнительная информация о массиве
        int positiveCount = 0;
        int negativeCount = 0;
        int zeroCount = 0;

        foreach (int num in array)
        {
            if (num > 0) positiveCount++;
            else if (num < 0) negativeCount++;
            else zeroCount++;
        }

        Console.WriteLine($"Положительных чисел: {positiveCount}");
        Console.WriteLine($"Отрицательных чисел: {negativeCount}");
        Console.WriteLine($"Нулей: {zeroCount}");
    }
}