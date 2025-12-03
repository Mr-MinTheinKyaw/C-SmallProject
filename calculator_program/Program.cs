using System;
namespace caculator_program
{
    class Program
    {
        static void Main(string[] args)
        {
            do{
                double num1 = 0;
                double num2 = 0;
                double result = 0;

                Console.WriteLine("------------------------");
                Console.WriteLine("Caculator Program!");
                Console.WriteLine("------------------------");

                Console.WriteLine("Enter number 1: ");
                num1 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Enter number 2: "); 
                num2 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Select an operator (+, -, *, /): ");
                
                switch(Console.ReadLine())
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                        {
                            result = num1 / num2;
                        }
                        else
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                            return;
                        }
                        break;
                    default:
                        Console.WriteLine("Error: Invalid operator.");
                        return;
                        
                }
                Console.WriteLine("The result is: " + result);
                Console.WriteLine("Do you want to perform another calculation? (y/n): ");
            } while (Console.ReadLine().ToLower() == "y");
                Console.WriteLine("Thank you for using the calculator program. Goodbye!");
                Console.ReadKey();
        }
    }
}