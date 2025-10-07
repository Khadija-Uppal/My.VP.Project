using System;

namespace My_Vp_Project
{
    internal class Question4
    {
        public void Solution()
        {
            Console.Write("Enter n: ");
            int n = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= n; i++)
                sum += i;

            Console.WriteLine($"Sum = {sum}");
        }
    }
}