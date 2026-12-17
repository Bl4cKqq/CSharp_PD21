using System;
using System.Text;

namespace Pr2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Random random = new Random();

            int[] arr1 = new int[5];
            Console.WriteLine("=== Одновимірний масив ===");
            for (int i = 0; i < arr1.Length; i++)
            {
                arr1[i] = random.Next(1, 21);
                Console.Write($"{arr1[i]} ");
            }
            Console.WriteLine("\n");

            int[,] arr2 = new int[2, 3];
            Console.WriteLine("=== Двовимірний масив ===");
            for (int i = 0; i < arr2.GetLength(0); i++)
            {
                for (int j = 0; j < arr2.GetLength(1); j++)
                {
                    arr2[i, j] = random.Next(1, 21);
                    Console.Write($"{arr2[i, j],3} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            int[][] arr3 = new int[3][];
            arr3[0] = new int[2];
            arr3[1] = new int[3];
            arr3[2] = new int[1];

            Console.WriteLine("=== Зубчастий масив ===");
            for (int i = 0; i < arr3.Length; i++)
            {
                for (int j = 0; j < arr3[i].Length; j++)
                {
                    arr3[i][j] = random.Next(1, 21);
                    Console.Write($"{arr3[i][j]} ");
                }
                Console.WriteLine();
            }
        }
    }
}
