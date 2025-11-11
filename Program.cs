using System;

public class Program
{
    
    public static (int? value, int? index) FindThirdPositive(int[] array)
    {
        // Починаємо рекурсивний пошук з iндексу 0 та лiчильника 0
        return FindThirdPositiveRecursive(array, 0, 0);
    }


    private static (int? value, int? index) FindThirdPositiveRecursive(int[] array, int currentIndex, int positiveCount)
    {

        if (currentIndex >= array.Length)
        {
            return (null, null);
        }


        int currentElement = array[currentIndex];


        if (currentElement > 0)
        {
            positiveCount++;


            if (positiveCount == 3)
            {
                return (currentElement, currentIndex);
            }
        }

        return FindThirdPositiveRecursive(array, currentIndex + 1, positiveCount);
    }


    public static void Main(string[] args)
    {

        int[] B = { -5, 10, -3, 0, 4, -8, 1, 15, -1, 2, -7, 6, 9, -4, 11, -2, 5, -12, 18, -6 };


        Console.WriteLine("Масив B:");
        Console.WriteLine($"[{string.Join(", ", B)}]");
        Console.WriteLine(new string('-', 30));

        var (value, index) = FindThirdPositive(B);

        if (value.HasValue) 
        {
            Console.WriteLine($"Знайдено третiй додатнiй елемент: {value.Value}");
            Console.WriteLine($"Його iндекс: {index.Value}");
        }
        else
        {
            Console.WriteLine("Третiй додатнiй елемент у масивi не знайдено.");
        }

        // Тест на випадок, коли елемента не iснує
        Console.WriteLine(new string('-', 30));
        int[] B_Failure = { -1, 2, -3, 4, -5, -6, -7, -8, -9, -10, -11, -12, -13, -14, -15, -16, -17, -18, -19, -20 };
        Console.WriteLine("Тестовий масив (менше 3-х додатнiх):");
        Console.WriteLine($"[{string.Join(", ", B_Failure)}]");

        var (value2, index2) = FindThirdPositive(B_Failure);
        if (!value2.HasValue)
        {
            Console.WriteLine("Третiй додатнiй елемент у масивi не знайдено (тест успiшний).");
        }
    }
}