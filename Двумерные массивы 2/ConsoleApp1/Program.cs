internal class Program
{
    static Random random = new Random();
    static void Fillarray(double[,] array)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
            Console.WriteLine("Введите число в формате (1,1): ");
            array[i,j] = Double.Parse(Console.ReadLine());
            }
        }
    }
    private static void Main(string[] args)
    {
        double[,] matrix1 = new double[random.Next (2,3), random.Next (2,3)];
        double[,] matrix2 = new double[random.Next (2,3), random.Next (2,3)];
        double[,] matrix3 = new double[random.Next (2,3), random.Next (2,3)];

        Fillarray(matrix1);
        Fillarray(matrix2);
        Fillarray(matrix3);

        Console.WriteLine("Исходная матрица 1:");
        PrintMatrix(matrix1);
        TransformMatrix(matrix1);
        Console.WriteLine("Преобразованная матрица 1:");
        PrintMatrix(matrix1);

        Console.WriteLine("\nИсходная матрица 2:");
        PrintMatrix(matrix2);
        TransformMatrix(matrix2);
        Console.WriteLine("Преобразованная матрица 2:");
        PrintMatrix(matrix2);

        Console.WriteLine("\nИсходная матрица 3:");
        PrintMatrix(matrix3);
        TransformMatrix(matrix3);
        Console.WriteLine("Преобразованная матрица 3:");
        PrintMatrix(matrix3);
    }
    static void TransformMatrix(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            double lastElement = matrix[i, cols - 1];
            // Проверяем, чтобы последний элемент строки был отличен от нуля
            if (lastElement != 0)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] /= lastElement;
                }
            }
        }
    }
    static void PrintMatrix(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }  
}