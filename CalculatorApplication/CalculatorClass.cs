using System;

namespace CalculatorApplication
{
    // Generic delegate declaration above the class
    public delegate T Formula<T>(T arg1, T arg2);

    public class CalculatorClass
    {
        // Generic delegate variable set to double data type
        public Formula<double> CalculateEvent;

        // Method to get sum of two numbers
        public double GetSum(double num1, double num2)
        {
            return num1 + num2;
        }

        // Method to get difference of two numbers
        public double GetDifference(double num1, double num2)
        {
            return num1 - num2;
        }

        // Challenge Exercise: Method to get product of two numbers
        public double GetProduct(double num1, double num2)
        {
            return num1 * num2;
        }

        // Challenge Exercise: Method to get quotient of two numbers
        public double GetQuotient(double num1, double num2)
        {
            if (num2 == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero");
            }
            return num1 / num2;
        }
    }
}
