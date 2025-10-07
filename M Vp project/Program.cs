using System;

namespace My_Vp_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Visual Programming Assignment ===");
                Console.WriteLine("1. Even or Odd Checker");
                Console.WriteLine("2. Simple Calculator");
                Console.WriteLine("3. Grade Evaluator");
                Console.WriteLine("4. Sum of Natural Numbers");
                Console.WriteLine("5. Multiplication Table");
                Console.WriteLine("6. Factorial Calculator");
                Console.WriteLine("7. Reverse a Number");
                Console.WriteLine("8. Array - Find Max and Min");
                Console.WriteLine("9. Array - Count Even and Odd");
                Console.WriteLine("10. Array - Search Element");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter your choice (0-10): ");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Press any key to continue...");
                    Console.ReadKey();
                    continue;
                }
                Console.Clear();

                switch (choice)
                {
                    case 1: new Question1().Solution(); break;
                    case 2: new Question2().Solution(); break;
                    case 3: new Question3().Solution(); break;
                    case 4: new Question4().Solution(); break;
                    case 5: new Question5().Solution(); break;
                    case 6: new Question6().Solution(); break;
                    case 7: new Question7().Solution(); break;
                    case 8: new Question8().Solution(); break;
                    case 9: new Question9().Solution(); break;
                    case 10: new Question10().Solution(); break;
                    case 0:
                        Console.WriteLine("Exiting program...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
    }
}