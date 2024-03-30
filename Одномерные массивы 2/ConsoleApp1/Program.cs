using System;

class Program
{
    static Random random = new Random();
    static void Fillarray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.WriteLine("Введите число: ");
            array[i] = Int32.Parse(Console.ReadLine());
        }
    }
    static void Main()
    {
        // Пример массива
        int[] array = new int[random.Next(5,10)];
        Fillarray(array);

        Console.WriteLine("Исходный массив:");
        PrintArray(array);

        // Преобразование массива
        int[] transformedArray = TransformArray(array);

        Console.WriteLine("\nПреобразованный массив:");
        PrintArray(transformedArray);
    }

    static int[] TransformArray(int[] array)
    {
        // Разделение массива на четные и нечетные элементы
        int[] evenNumbers = Array.FindAll(array, x => x % 2 == 0);
        int[] oddNumbers = Array.FindAll(array, x => x % 2 != 0);

        // Объединение четных и нечетных элементов в новом массиве
        int[] transformedArray = evenNumbers.Concat(oddNumbers).ToArray();

        return transformedArray;
    }

    static void PrintArray(int[] array)
    {
        foreach (var element in array)
        {
            Console.Write(element + " ");
        }
        Console.WriteLine();
    }
}