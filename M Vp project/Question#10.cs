using System;

namespace My_Vp_Project
{
    internal class Question10
    {
        public void Solution()
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Enter number to search: ");
            int target = int.Parse(Console.ReadLine());
            bool found = false;

            foreach (int n in arr)
                if (n == target) { found = true; break; }

            Console.WriteLine(found ? "Number found in array." : "Number not found.");
        }
    }
}