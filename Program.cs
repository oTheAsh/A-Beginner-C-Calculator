using System;

namespace SimpleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-*-*-*-*-*-*-* Simple Calculator *-*-*-*-*-*-*-");
            Console.WriteLine();

            while (true)
            {
                Console.Write("Select an operation (+, -, *, /) or press 'q' to quit = ");
                char operation = Convert.ToChar(Console.ReadLine());
                Console.WriteLine();

                if (operation == 'q')
                {
                    Console.WriteLine("Closing the calculator...");
                    break;
                }

                Console.Write("Enter the first number = ");
                double firstNumber = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter the second number = ");
                double secondNumber = Convert.ToDouble(Console.ReadLine());

                if (operation == '+')
                {
                    Console.WriteLine("Addition result = " + (firstNumber + secondNumber));
                }
                else if (operation == '-')
                {
                    Console.WriteLine("Subtraction result = " + (firstNumber - secondNumber));
                }
                else if (operation == '*')
                {
                    Console.WriteLine("Multiplication result = " + (firstNumber * secondNumber));
                }
                else if (operation == '/')
                {
                    if (secondNumber != 0)
                    {
                        Console.WriteLine("Division result = " + (firstNumber / secondNumber));
                    }
                    else
                    {
                        Console.WriteLine("Cannot divide by zero.");
                    }
                }
                else
                {
                    Console.WriteLine("Please select a valid operation.");
                }
            }
        }
    }
}