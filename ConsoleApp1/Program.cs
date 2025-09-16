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
            

            Sort(numbers);
            Console.WriteLine("\nSortert array:");
            PrintArray(numbers);
            


            //ekstraoppgaven med random array

            Console.WriteLine("\nRandom array: ");
            int[] randomArray = GenerateArray(5);
            PrintArray(randomArray);

            Console.WriteLine("\nSortert random array: ");
            Sort(randomArray);
            PrintArray(randomArray);


            string filePath = @"C:\Users\tilln\Documents\Programming\array.txt";


            WriteArrayToFile(randomArray, filePath);
            Console.WriteLine($"\nArray skrevet til fil: {filePath}");

            // litt ekstra 
            int[] numbersFromFile = ReadArrayFromFile(filePath);
            Console.WriteLine("\nArray hentet fra fil:");
            PrintArray(numbersFromFile);

            int[] arrayFromFile = new int[5];
            FillArrayFromFile(arrayFromFile, @"C:\Users\tilln\Documents\Programming\array.txt");

            Console.WriteLine("\nArray fylt fra fil: ");
            PrintArray(arrayFromFile);


            Console.ReadLine();
        }

        static int[] GenerateArray(int size)
        {
            Random rand = new Random();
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
            string content = string.Join(" ", arr);
            File.WriteAllText(filePath, content);
        }

        static int[] ReadArrayFromFile(string filePath)
        {
            string content = File.ReadAllText(filePath);

            string[] parts = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            int[] arr = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                arr[i] = int.Parse(parts[i]);
            }

            return arr;
        }

        static void FillArrayFromFile(int[] arr, string filePath)
        {
            string content = File.ReadAllText(filePath);
            string[] parts = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < arr.Length && i < parts.Length; i++)
            {
                arr[i] = int.Parse(parts[i]);
            }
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