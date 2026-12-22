using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7._2._1
{
    public class MyArray
    {
        public int[] CreateNumberArray()
        {
            Console.Write("Input the number of elements to be stored in the array : ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine($"Input {n} elements in the array :");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"element - {i} : ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine();
            return arr;
        }

        public (int[], int) CreateRandomArrayWithNumbersMinusOne()
        {
            Console.Write("Input the number of elements to be stored in the array : ");
            int n = int.Parse(Console.ReadLine());
            int missingNum = Random.Shared.Next(0, n);
            int[] arr = new int[n];

            // To check the progress. and make sure final answer is correct.
            Console.WriteLine($"Missing number is : {missingNum}");

            // create array with numbers 0 to n except one missing random number.
            int index = 0;
            for (int i = 0; i <= n; i++)
            {
                if (i == missingNum) continue;
                arr[index++] = i;
            }

            // shuffle
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int randIndex = Random.Shared.Next(0, i + 1);
                // tuple to swap numbers.
                (arr[i], arr[randIndex]) = (arr[randIndex], arr[i]);
            }
            Console.WriteLine();
            return (arr, n);
        }
    }
}
