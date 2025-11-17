using System;

namespace dz2
{
    internal class Program
    {
        static void PrintArray(int[] array)
        {
            foreach (int item in array)
                Console.Write(item + " ");
            Console.WriteLine("\n");
        }

        static void Main(string[] args)
        {
            Random rand = new Random();

            int[] myArray = new int[10];

            for (int i = 0; i < myArray.Length; i++)
                myArray[i] = rand.Next(-5, 6);

            Console.WriteLine("Array:");
            PrintArray(myArray);

            /*--------------- 1 ЗАВДАННЯ ---------------*/
            int index = 0;

            for (int i = 0; i < myArray.Length; i++)
            {
                if (myArray[i] != 0)
                {
                    myArray[index] = myArray[i];
                    index++;
                }
            }

            for (int i = index; i < myArray.Length; i++)
                myArray[i] = -1;

            Console.WriteLine("Compressed array (0 removed, -1 filled):");
            PrintArray(myArray);

            /*--------------- 2 ЗАВДАННЯ ---------------*/
            int[] result = new int[myArray.Length];

            int indexNeg = 0;

            
            for (int i = 0; i < myArray.Length; i++)
            {
                if (myArray[i] < 0)
                {
                    result[indexNeg] = myArray[i];
                    indexNeg++;
                }
            }

            int indexPos = indexNeg;

            
            for (int i = 0; i < myArray.Length; i++)
            {
                if (myArray[i] >= 0)
                {
                    result[indexPos] = myArray[i];
                    indexPos++;
                }
            }

            Console.WriteLine("Transformed array (negatives first, then positives and 0):");
            PrintArray(result);

            /*--------------- 3 ЗАВДАННЯ ---------------*/
            
            Console.Write("Enter a number to search for: ");
            int num = Convert.ToInt32(Console.ReadLine());

            int count = 0;

            for (int i = 0; i < myArray.Length; i++)
                if (myArray[i] == num)
                    count++;

            Console.WriteLine($"The number {num} occurs in the array {count} times.");
        }
    }
}
