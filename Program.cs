using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("АНАЛИЗ АЛГОРИТМОВ ПОИСКА\n");

        int[] sizes = { 1000, 5000, 10000, 50000, 100000, 500000, 1000000 };
        var rand = new Random();

        // Хранение результатов
        var results = new Dictionary<string, List<double>>();
        results["Последовательный"] = new List<double>();
        results["Бинарный"] = new List<double>();
        results["Интерполяционный"] = new List<double>();

        Console.WriteLine("Размер\t\tПоследоват.\tБинарн.\tИнтерпол.");
        Console.WriteLine(new string('-', 60));

        foreach (int size in sizes)
        {
            // Генерация массива со случайным шагом
            int[] arr = new int[size];
            int val = rand.Next(1, 100);
            for (int i = 0; i < size; i++)
            {
                arr[i] = val;
                val += rand.Next(1, 11);
            }

            int target = arr[rand.Next(size)];

            // Замер времени для каждого метода
            results["Последовательный"].Add(Measure(() => SequentialSearch(arr, target)));
            results["Бинарный"].Add(Measure(() => BinarySearch(arr, target)));
            results["Интерполяционный"].Add(Measure(() => InterpolationSearch(arr, target)));

            Console.WriteLine($"{size,8:N0}\t{results["Последовательный"].Last(),10:F3}\t" +
                            $"{results["Бинарный"].Last(),6:F3}\t{results["Интерполяционный"].Last(),8:F3}");
        }

        // Статистика
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine($"Среднее время (мс):");
        Console.WriteLine($"  Последовательный: {results["Последовательный"].Average():F3}");
        Console.WriteLine($"  Бинарный:         {results["Бинарный"].Average():F3}");
        Console.WriteLine($"  Интерполяционный: {results["Интерполяционный"].Average():F3}");

        Console.WriteLine($"\nДля массива {sizes.Last():N0}:");
        Console.WriteLine($"  Последовательный: {results["Последовательный"].Last():F3} мс");
        Console.WriteLine($"  Бинарный:         {results["Бинарный"].Last():F3} мс");
        Console.WriteLine($"  Интерполяционный: {results["Интерполяционный"].Last():F3} мс");

        double speed = results["Последовательный"].Average() / results["Бинарный"].Average();
        Console.WriteLine($"\nБинарный быстрее в {speed:F0} раз");
        speed = results["Последовательный"].Average() / results["Интерполяционный"].Average();
        Console.WriteLine($"Интерполяционный быстрее в {speed:F0} раз");

        Console.WriteLine("\nТеоретические оценки сложности:");
        Console.WriteLine("  Последовательный: O(n)");
        Console.WriteLine("  Бинарный:         O(log n)");
        Console.WriteLine("  Интерполяционный: O(log log n) в среднем");

        Console.WriteLine("\nНажмите любую клавишу...");
        Console.ReadKey();
    }

    // Метод для измерения времени выполнения
    static double Measure(Func<int> action)
    {
        GC.Collect();
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds;
    }

    // a. Последовательный поиск
    static int SequentialSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == target) return i;
        return -1;
    }

    // b. Бинарный поиск
    static int BinarySearch(int[] arr, int target)
    {
        int left = 0, right = arr.Length - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (arr[mid] == target) return mid;
            if (arr[mid] < target) left = mid + 1;
            else right = mid - 1;
        }
        return -1;
    }

    // c. Интерполяционный поиск
    static int InterpolationSearch(int[] arr, int target)
    {
        int left = 0, right = arr.Length - 1;
        while (left <= right && target >= arr[left] && target <= arr[right])
        {
            if (arr[right] == arr[left])
                return arr[left] == target ? left : -1;

            int pos = left + (int)((double)(target - arr[left]) * (right - left) / (arr[right] - arr[left]));

            if (pos < left || pos > right) return -1;
            if (arr[pos] == target) return pos;
            if (arr[pos] < target) left = pos + 1;
            else right = pos - 1;
        }
        return -1;
    }
}
