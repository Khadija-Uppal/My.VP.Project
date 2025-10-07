using System;

namespace My_Vp_Project
{
    internal class Question8
    {
        public void Solution()
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int max = arr[0], min = arr[0];
            foreach (int n in arr)
            {
                if (n > max) max = n;
                if (n < min) min = n;
            }

            Console.WriteLine($"Maximum = {max}, Minimum = {min}");
        }
    }
}