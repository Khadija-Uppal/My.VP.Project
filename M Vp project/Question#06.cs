using System;

namespace My_Vp_Project
{
    internal class Question6
    {
        public void Solution()
        {
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            int fact = 1, i = 1;

            while (i <= n)
                fact *= i++;

            Console.WriteLine($"Factorial = {fact}");
        }
    }
}