
using System;

namespace MethodClassAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the class.
            MathOperations math = new MathOperations();

            // Call the method using arguments in parameter order.
            math.ProcessNumbers(5, 20);

            // Call the method using named arguments.
            math.ProcessNumbers(firstNumber: 8, secondNumber: 30);
        }
    }
}
