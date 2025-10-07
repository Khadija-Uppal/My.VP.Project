using System;

namespace My_Vp_Project
{
    internal class Question7
    {
        public void Solution()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            int rev = 0;

            while (num > 0)
            {
                rev = rev * 10 + num % 10;
                num /= 10;
            }

            Console.WriteLine($"Reversed number: {rev}");
        }
    }
}