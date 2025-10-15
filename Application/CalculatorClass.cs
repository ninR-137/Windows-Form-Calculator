using System;

namespace CalculatorApplication
{
    // Generic delegate declaration (Step 4)
    public delegate T Formula<T>(T arg1, T arg2);

    public class CalculatorClass
    {
        // Generic delegate variable (Step 5)
        public Formula<double>? formula;

        // Event accessor with add and remove methods (Step 7)
        private Formula<double>? calculateEvent;
        public event Formula<double> CalculateEvent
        {
            add
            {
                Console.WriteLine("Added the Delegate");
                calculateEvent += value;
            }
            remove
            {
                Console.WriteLine("Removed the Delegate");
                calculateEvent -= value;
            }
        }

        // Method to get sum (Step 6)
        public double GetSum(double num1, double num2)
        {
            return num1 + num2;
        }

        // Method to get difference (Step 6)
        public double GetDifference(double num1, double num2)
        {
            return num1 - num2;
        }

        // Challenge Exercise: Method to get product (Step 12)
        public double GetProduct(double num1, double num2)
        {
            return num1 * num2;
        }

        // Challenge Exercise: Method to get quotient (Step 12)
        public double GetQuotient(double num1, double num2)
        {
            return num1 / num2;
        }
    }
}
