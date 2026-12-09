using System;

class Program
{
    // Ввод матрицы построчно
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

                try
                {
                    for (int j = 0; j < m; j++)
                        matrix[i, j] = double.Parse(parts[j]);
                    break; // строка введена корректно
                }
                catch (FormatException)
                {
                    Console.WriteLine("Есть нечисловое значение. Повторите ввод строки.");
                }
            }
        }
        return matrix;
    }


    // Вывод матрицы по столбцам
    static void PrintByColumns(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        int m = matrix.GetLength(1);
        for (int j = 0; j < m; j++)          // внешний цикл — по столбцам
        {
            for (int i = 0; i < n; i++)      // внутренний — вниз по строке
                Console.Write(matrix[i, j] + " ");
            Console.WriteLine();
        }
    }

    static void Main()
    {
        Console.Write("Введите n (строки): ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите m (столбцы): ");
        int m = int.Parse(Console.ReadLine());

        double[,] matrix = ReadMatrix(n, m);

        Console.WriteLine("Вывод по столбцам:");
        PrintByColumns(matrix);
    }
}
