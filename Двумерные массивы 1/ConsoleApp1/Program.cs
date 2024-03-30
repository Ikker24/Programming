using System;

class Program
{
    static Random random = new Random();
    
    static void Fillarray(int[,] array)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
            Console.WriteLine("Введите число: ");
            array[i,j] = Int32.Parse(Console.ReadLine());
            }
        }
    }
    static void Main()
    {
        int[,] matrix = new int[random.Next (2,3), random.Next (2,3)];
        Fillarray(matrix);

        Console.WriteLine("Исходная матрица:");
        PrintMatrix(matrix);

        RotateMatrixClockwise(matrix, 1); // Указываем количество позиций сдвига

        Console.WriteLine("\nМатрица после сдвига по часовой стрелке на одну позицию:");
        PrintMatrix(matrix);
    }

    static void RotateMatrixClockwise(int[,] matrix, int positions)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int k = 0; k < positions; k++)
        {
            for (int layer = 0; layer < Math.Min(rows, cols) / 2; layer++)
            {
                int first = layer;
                int last = Math.Min(rows, cols) - 1 - layer;

                for (int i = first; i < last; i++)
                {
                    int temp = matrix[layer, i];
                    matrix[layer, i] = matrix[last - i + layer, first];
                    matrix[last - i + layer, first] = matrix[last, last - i + layer];
                    matrix[last, last - i + layer] = matrix[i, last];
                    matrix[i, last] = temp;
                }
            }
        }
    }

    static void PrintMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
