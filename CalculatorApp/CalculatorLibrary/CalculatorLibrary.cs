using Newtonsoft.Json;

namespace CalculatorLibrary
{
    public record Calculation(int index, string Operation, double Result);

    public class Calculator
    {
        JsonWriter writer;
        readonly string previousCalculationsFile = "calculator.json";
        List<Calculation> previousOperations = [];

        public Calculator()
        {
            StreamWriter logFile = File.CreateText(previousCalculationsFile);
            logFile.AutoFlush = true;
            writer = new JsonTextWriter(logFile);
            writer.Formatting = Formatting.Indented;
            writer.WriteStartObject();
            writer.WritePropertyName("Operations");
            writer.WriteStartArray();
        }

        public double GetUserInput()
        {
            string? numInput = Console.ReadLine();

            double cleanNum = 0;
            while (!double.TryParse(numInput, out cleanNum))
            {
                Console.Write("This is not valid input. Please enter a numeric value: ");
                numInput = Console.ReadLine();
            }

            return cleanNum;
        }

        // CalculatorLibrary.cs
        public double DoOperation(double num1, double num2, string op)
        {
            double result = double.NaN; // Default value is "not-a-number" if an operation, such as division, could result in an error.

            writer.WriteStartObject();
            writer.WritePropertyName("Operand1");
            writer.WriteValue(num1);
            writer.WritePropertyName("Operand2");
            writer.WriteValue(num2);
            writer.WritePropertyName("Operation");
            // Use a switch statement to do the math.
            switch (op)
            {
                case "a":
                    result = num1 + num2;
                    writer.WriteValue("Add");
                    previousOperations.Add(
                        new(previousOperations.Count, $"{num1}+{num2}={result}", result)
                    );
                    break;
                case "s":
                    result = num1 - num2;
                    writer.WriteValue("Subtract");
                    previousOperations.Add(
                        new(previousOperations.Count, $"{num1}-{num2}={result}", result)
                    );
                    break;
                case "m":
                    result = num1 * num2;
                    writer.WriteValue("Multiply");
                    previousOperations.Add(
                        new(previousOperations.Count, $"{num1}*{num2}={result}", result)
                    );
                    break;
                case "d":
                    // Ask the user to enter a non-zero divisor.
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                        previousOperations.Add(
                            new(previousOperations.Count, $"{num1}/{num2}={result}", result)
                        );
                    }
                    writer.WriteValue("Divide");
                    break;
                // Return text for an incorrect option entry.
                default:
                    break;
            }
            writer.WritePropertyName("Result");
            writer.WriteValue(result);
            writer.WriteEndObject();

            RecordUse();

            return result;
        }

        // CalculatorLibrary.cs
        public void Finish()
        {
            writer.WriteEndArray();
            writer.WriteEndObject();
            writer.Close();
        }

        public void RecordUse()
        {
            string counterPath = "usageRecord.log";

            int usageAmount = 0;

            if (File.Exists(counterPath))
            {
                int.TryParse(File.ReadAllText(counterPath), out usageAmount);
            }

            usageAmount++;

            File.WriteAllText(counterPath, usageAmount.ToString());
        }

        public void DeletePreviousCalculations()
        {
            previousOperations = [];
            Console.WriteLine("List deleted!");
        }

        public void ShowPreviousOperations()
        {
            foreach (Calculation item in previousOperations)
            {
                Console.WriteLine($"Index: {item.index}, Calculation: {item.Operation}");
            }
        }
    }
}
