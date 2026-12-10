using System;

namespace MethodClassAssignment
{
    public class MathOperations
    {
        // Perform math on the first integer and display the second.
        public void ProcessNumbers(int firstNumber, int secondNumber)
        {
            // Multiply the first integer by two.
            int result = firstNumber * 2;

            // Display the calculation and the second integer.
            Console.WriteLine($"First number doubled: {result}");
            Console.WriteLine($"Second number: {secondNumber}");
        }
    }
}
