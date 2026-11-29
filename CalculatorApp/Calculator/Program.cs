using System;
using System.Text.RegularExpressions;
using CalculatorLibrary;

class Program
{
    static void Main(string[] args)
    {
        bool endApp = false;
        // Display title as the C# console calculator app.
        Console.WriteLine("Console Calculator in C#\r");
        Console.WriteLine("------------------------\n");

        Calculator calculator = new Calculator();

        while (!endApp)
        {
            // Declare variables and set to empty
            double result = 0;

            // Ask the user to type the first number.
            Console.Write("Type a number, and then press Enter: ");
            double numInput1 = calculator.GetUserInput();

            // Ask the user to type the second number.
            Console.Write("Type another number, and then press Enter: ");
            double numInput2 = calculator.GetUserInput();

            // Ask the user to choose an operator.
            Console.WriteLine("Choose an operator from the following list:");
            Console.WriteLine("\ta - Add");
            Console.WriteLine("\ts - Subtract");
            Console.WriteLine("\tm - Multiply");
            Console.WriteLine("\td - Divide");
            Console.Write("Your option? ");

            string? op = Console.ReadLine();

            // Validate input is not null, and matches the pattern
            if (op == null || !Regex.IsMatch(op, "^(a|s|m|d)$"))
            {
                Console.WriteLine("Error: Unrecognized input.");
            }
            else
            {
                try
                {
                    result = calculator.DoOperation(numInput1, numInput2, op);
                    if (double.IsNaN(result))
                    {
                        Console.WriteLine("This operation will result in a mathematical error.\n");
                    }
                    else
                        Console.WriteLine("Your result: {0:0.##}\n", result);
                }
                catch (Exception e)
                {
                    Console.WriteLine(
                        "Oh no! An exception occurred trying to do the math.\n - Details: "
                            + e.Message
                    );
                }
            }
            Console.WriteLine("------------------------\n");

            // Wait for the user to respond before closing.
            Console.Write(
                "Press 'n' and Enter to close the app, 'del' and Enter to delete previous calculations, 'list' and Enter to show all previous operations or press any other key and Enter to continue: "
            );

            string? userInput = Console.ReadLine();

            if (userInput == "n")
            {
                endApp = true;
            }
            else if (userInput == "del")
            {
                calculator.DeletePreviousCalculations();
            }
            else if (userInput == "list")
            {
                calculator.ShowPreviousOperations();
            }

            Console.WriteLine("\n"); // Friendly linespacing.
        }
        calculator.Finish();
        return;
    }
}
