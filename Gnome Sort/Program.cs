using System;

class GnomeSortDemo
{
    static void GnomeSort(int[] array)
    {
        int index = 0;

        while (index < array.Length)
        {
            if (index == 0 || array[index] >= array[index - 1])
            {
                index++;
            }
            else
            {
                int temp = array[index];
                array[index] = array[index - 1];
                array[index - 1] = temp;
                index--;
            }
        }
    }

    static void Main()
    {
        int[] numbers = { 34, 2, 10, -9, 5 };

        Console.WriteLine("Original array:");
        PrintArray(numbers);

        GnomeSort(numbers);

        Console.WriteLine("\nSorted array (Gnome Sort):");
        PrintArray(numbers);

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static void PrintArray(int[] array)
    {
        foreach (int n in array)
        {
            Console.Write(n + " ");
        }
        Console.WriteLine();
    }
}
