using System;

namespace My_Vp_Project
{
    internal class Question2
    {
        public void Solution()
        {
            Console.Write("Enter first number: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            char op = Console.ReadKey().KeyChar;
            Console.WriteLine();

            Console.Write("Enter second number: ");
            double b = double.Parse(Console.ReadLine());

            switch (op)
            {
                case '+': Console.WriteLine($"Result: {a + b}"); break;
                case '-': Console.WriteLine($"Result: {a - b}"); break;
                case '*': Console.WriteLine($"Result: {a * b}"); break;
                case '/': Console.WriteLine(b != 0 ? $"Result: {a / b}" : "Cannot divide by zero!"); break;
                default: Console.WriteLine("Invalid operator!"); break;
            }
        }
    }
}