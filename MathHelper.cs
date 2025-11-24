using System;

namespace UtilityExample
{
    public static class MathHelper
    {
        // Static method to calculate average of an integer array
        public static double CalculateAverage(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("Array cannot be null or empty");

            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }

            return (double)sum / numbers.Length;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of elements: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] values = new int[n];

            Console.WriteLine("Enter the elements:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Element {i + 1}: ");
                values[i] = Convert.ToInt32(Console.ReadLine());
            }

            double avg = MathHelper.CalculateAverage(values);
            Console.WriteLine("\nThe average is: " + avg);
        }
    }
}
