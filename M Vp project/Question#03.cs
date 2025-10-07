using System;

namespace My_Vp_Project
{
    internal class Question3
    {
        public void Solution()
        {
            Console.Write("Enter marks (0–100): ");
            int marks = int.Parse(Console.ReadLine());

            string grade = marks >= 85 ? "A" :
                           marks >= 70 ? "B" :
                           marks >= 55 ? "C" :
                           marks >= 40 ? "D" : "F";

            Console.WriteLine($"Grade: {grade}");
        }
    }
}