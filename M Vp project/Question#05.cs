using System;

namespace My_Vp_Project
{
    internal class Question5
    {
        public void Solution()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
                Console.WriteLine($"{num} x {i} = {num * i}");
        }
    }
}