using System;

namespace GitExercise
{
    public static class OptionsManager
    {
        public static string[] OptionsList = {
            "a - Add",
            "s - Subtract",
            "m - Multiply",
            "pow - Power",
            "log - Logarithm",
            "fact - Sum of 2 factorials"
        };

        public static void Add(double a, double b)
        {
            Console.WriteLine($"{a} + {b} = {a + b}");
        }

        public static void Multiply(double a, double b)
        {
            Console.WriteLine($"{a} x {b} = {a * b}");
        }

        public static void Subtract(double a, double b)
        {
            Console.WriteLine($"{a} - {b} = {a - b}");
        }

        public static void Power(double a, double b)
        {
            Console.WriteLine($"{a} ^ {b} = {Math.Pow(a, b)}");
        }

        public static void Log(double a, double b)
        {
            Console.WriteLine($"Log of {a} with base {b} = {Math.Log(a, b)}");
        }

        public static void Factorial(double a, double b)
        {
            if (!(a >= 0 && a <= 20 && b >= 0 && b <= 20)
                || a != Math.Truncate(a)
                || b != Math.Truncate(b))
            {
                Console.WriteLine("Invalid factorial numbers!");
                return;
            }

            long factA = CalculateFact((int)a);
            long factB = CalculateFact((int)b);

            Console.WriteLine($"{a}! + {b}! = {factA + factB}");
        }

        private static long CalculateFact(int a)
        {
            long result = 1;

            for (int i = 1; i <= a; i++)
            {
                result = result * i;
            }

            return result;
        }
    }
}