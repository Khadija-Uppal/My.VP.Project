using System;

namespace My_Vp_Project
{
    internal class Question1
    {
        public void Solution()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine(num % 2 == 0 ? "Even number" : "Odd number");
        }
    }
}