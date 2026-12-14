using System;

namespace GitExercise
{
    public static class OptionsManager
    {
        public static string[] OptionsList =
        {
            "a - Add",
            "s - Subtract",
            "m - Multiply",
            "pow - Power",
            "log - Logarithm",
            "fact - Sum of 2 factorials"
        };

        public static void Add(double a, double b)
        {
            Console.WriteLine(a + b);
        }

        public static void Subtract(double a, double b)
        {
            Console.WriteLine(a - b);
        }

        public static void Multiply(double a, double b)
        {
            Console.WriteLine(a * b);
        }

        public static void Power(double a, double b)
        {
            Console.WriteLine(Math.Pow(a, b));
        }

        public static void Log(double a, double b)
        {
            Console.WriteLine(Math.Log(a, b));
        }

        public static void Factorial(double a, double b)
        {
            if (a < 0 || b < 0 || a > 20 || b > 20 ||
                a != Math.Truncate(a) || b != Math.Truncate(b))
            {
                Console.WriteLine("Invalid factorial numbers!");
                return;
            }

            long factA = CalculateFact((int)a);
            long factB = CalculateFact((int)b);

            Console.WriteLine(factA + factB);
        }

        private static long CalculateFact(int a)
        {
            long result = 1;

            for (int i = 1; i <= a; i++)
            {
                result *= i;
            }

            return result;
        }
    }
}