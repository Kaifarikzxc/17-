using System;
using System.IO;

namespace MatrixSwapApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length > 0 && args[0].ToLower() == "test")
            {
                RunTest();
            }
            else
            {
                RunProgram();
            }
        }

        // Основная программа для работы с пользователем
        static void RunProgram()
        {
            Console.Write("Введите количество строк (n): ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Введите количество столбцов (m): ");
            int m = int.Parse(Console.ReadLine());

            int[,] matrix = new int[n, m];

            Console.WriteLine("Введите элементы матрицы построчно (через пробел):");
            for (int i = 0; i < n; i++)
            {
                string[] input = Console.ReadLine().Split();
                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = int.Parse(input[j]);
                }
            }

            SwapRowsWithMaxMin(matrix, n, m);

            Console.WriteLine("\nМатрица после обмена строк:");
            PrintMatrix(matrix, n, m);
        }

        // Метод тестирования
        static void RunTest()
        {
            // Тестовые данные
            string input = "3\n3\n1 2 3\n4 5 6\n7 8 9\n";
            string expectedOutputContains = "7\t8\t9"; // строка с max после обмена

            var sr = new StringReader(input);
            Console.SetIn(sr);

            var sw = new StringWriter();
            Console.SetOut(sw);

            RunProgram(); // запуск основной программы с тестовыми данными

            string output = sw.ToString();

            if (output.Contains(expectedOutputContains))
                Console.WriteLine("\nТест пройден!");
            else
                Console.WriteLine("\nТест не пройден!");
        }

        // Метод для обмена строк с max и min
        static void SwapRowsWithMaxMin(int[,] matrix, int n, int m)
        {
            int maxVal = matrix[0, 0], minVal = matrix[0, 0];
            int maxRow = 0, minRow = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxRow = i;
                    }
                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        minRow = i;
                    }
                }
            }

            for (int j = 0; j < m; j++)
            {
                int temp = matrix[maxRow, j];
                matrix[maxRow, j] = matrix[minRow, j];
                matrix[minRow, j] = temp;
            }
        }

        // Метод для вывода матрицы
        static void PrintMatrix(int[,] matrix, int n, int m)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
