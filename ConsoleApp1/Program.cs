using System;
using System.IO;

namespace SortArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 34, 7, 23, 32, 5, 62 };
            Console.WriteLine("array før sortering:");
            PrintArray(numbers);
            Console.WriteLine();

            Sort(numbers);
            Console.WriteLine("Sortert array:");
            PrintArray(numbers);
            Console.WriteLine();

            //ekstraoppgaven med random array

            Console.WriteLine("Random array: ");
            int[] randomArray = GenerateArray(5, 42);
            PrintArray(randomArray);
            Console.WriteLine();

            Console.WriteLine("Sortert random array: ");
            Sort(randomArray);
            PrintArray(randomArray);


            // 2. Skriv array til fil
            string filePath = "array.txt";  // Filen lagres i prosjektmappen
            WriteArrayToFile(randomArray, filePath);
            Console.WriteLine($"Array skrevet til fil: {filePath}");

            // 3. Les array fra fil
            int[] numbersFromFile = ReadArrayFromFile(filePath);
            Console.WriteLine("\nArray hentet fra fil:");
            PrintArray(numbersFromFile);

            Console.ReadLine();
        }

        static int[] GenerateArray(int size, int seed)
        {
            Random rand = new Random(seed);
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = rand.Next(1, 101);
            return arr;
        }
        static void PrintArray(int[] arr) 
        {
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }

        static void WriteArrayToFile(int[] arr, string filePath)
        {
            // Konverter array til en tekststreng (tall separert med mellomrom)
            string content = string.Join(" ", arr);

            // Skriv tekst til fil
            File.WriteAllText(filePath, content);
        }
        static int[] ReadArrayFromFile(string filePath)
        {
            string content = File.ReadAllText(filePath);

            // Split med char-array og StringSplitOptions
            string[] parts = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            int[] arr = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                arr[i] = int.Parse(parts[i]);
            }

            return arr;
        }



        static void Sort(int[] arr)
        {
            int tmp;
            int n = arr.Length;

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[i]) 
                    {
                        tmp = arr[i]; 
                        arr[i] = arr[j];
                        arr[j] = tmp;
                    }
                }
            }
        }
    }
}