using System;

namespace My_Vp_Project
{
    internal class Question9
    {
        public void Solution()
        {
            int[] arr = new int[10];
            int even = 0, odd = 0;

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
                if (arr[i] % 2 == 0) even++; else odd++;
            }

            Console.WriteLine($"Even numbers: {even}");
            Console.WriteLine($"Odd numbers: {odd}");
        }
    }
}