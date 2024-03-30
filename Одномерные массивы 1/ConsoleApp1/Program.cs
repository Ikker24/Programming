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

        // Переменные для хранения информации о текущем участке
        int currentStart = 0;
        int currentLength = 1;

        // Переменные для хранения информации о самом длинном участке
        int maxLength = 1;
        int maxStart = 0;
        int numberInLongestSequence = array[0];

        // Итерация по массиву, начиная со второго элемента
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] == array[i - 1])
            {
                // Элементы подряд идущие, увеличиваем текущую длину
                currentLength++;

                // Если текущая длина больше максимальной, обновляем информацию о самом длинном участке
                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                    maxStart = currentStart;
                    numberInLongestSequence = array[i];
                }
            }
            else
            {
                // Элементы не подряд идущие, сбрасываем текущую длину и обновляем начало текущего участка
                currentLength = 1;
                currentStart = i;
            }
        }

        // Вывод результата
        Console.WriteLine($"Самый длинный участок подряд идущих чисел начинается с индекса {maxStart} и имеет длину {maxLength}.");
        Console.WriteLine($"Число, входящее в этот участок: {numberInLongestSequence}");
    }
}