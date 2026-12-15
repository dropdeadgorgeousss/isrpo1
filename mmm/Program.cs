using System;
using System.Globalization;

class Program
{
    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int v) && v > 0)
                return v;
            Console.WriteLine("Введите положительное целое число. Повторите.");
        }
    }

    static double[,] ReadMatrix(int n, int m)
    {
        var matrix = new double[n, m];
        for (int i = 0; i < n; i++)
        {
            while (true)
            {
                Console.Write($"Строка {i + 1} ({m} чисел): ");
                string input = Console.ReadLine() ?? "";
                var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != m)
                {
                    Console.WriteLine($"Нужно ввести ровно {m} чисел, вы ввели {parts.Length}. Повторите.");
                    continue;
                }

                bool ok = true;
                for (int j = 0; j < m; j++)
                {
                    // поддерживаем и точку, и запятую как разделитель
                    string normalized = parts[j].Replace(',', '.');
                    if (!double.TryParse(normalized, NumberStyles.Float,
                                          CultureInfo.InvariantCulture, out double val))
                    {
                        Console.WriteLine($"«{parts[j]}» — не число. Повторите строку.");
                        ok = false;
                        break;
                    }
                    matrix[i, j] = val;
                }

                if (ok) break;
            }
        }
        return matrix;
    }

    static void PrintByColumns(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        int m = matrix.GetLength(1);
        for (int j = 0; j < m; j++)
        {
            for (int i = 0; i < n; i++)
                Console.Write(matrix[i, j] + " ");
            Console.WriteLine();
        }
    }

    static void Main()
    {
        int n = ReadInt("Введите n (строки): ");
        int m = ReadInt("Введите m (столбцы): ");

        double[,] matrix = ReadMatrix(n, m);

        Console.WriteLine("Вывод по столбцам:");
        PrintByColumns(matrix);
    }
}