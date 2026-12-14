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

<<<<<<< HEAD
        public static void Multiply(double a, double b)
        {
            Console.WriteLine(a * b);
        }

        public static void Power(double a, double b)
        {
            Console.WriteLine(Math.Pow(a, b));
=======
        public static void Power(double a, double b)
        {
            Console.WriteLine($"{a} ^ {b} = {Math.Pow(a, b)}");
>>>>>>> Dev-C
        }

        public static void Log(double a, double b)
        {
<<<<<<< HEAD
            Console.WriteLine(Math.Log(a, b));
=======
            Console.WriteLine($"Log of {a} with base {b} = {Math.Log(a, b)}");
>>>>>>> Dev-C
        }

        public static void Factorial(double a, double b)
        {
<<<<<<< HEAD
            if (a < 0 || b < 0 || a > 20 || b > 20 ||
                a != Math.Truncate(a) || b != Math.Truncate(b))
=======
            if (!(a >= 0 && a <= 20 && b >= 0 && b <= 20)
                || a != Math.Truncate(a)
                || b != Math.Truncate(b))
>>>>>>> Dev-C
            {
                Console.WriteLine("Invalid factorial numbers!");
                return;
            }

            long factA = CalculateFact((int)a);
            long factB = CalculateFact((int)b);

<<<<<<< HEAD
            Console.WriteLine(factA + factB);
=======
            Console.WriteLine($"{a}! + {b}! = {factA + factB}");
>>>>>>> Dev-C
        }

        private static long CalculateFact(int a)
        {
            long result = 1;

            for (int i = 1; i <= a; i++)
            {
<<<<<<< HEAD
                result *= i;
=======
                result = result * i;
>>>>>>> Dev-C
            }

            return result;
        }
    }
}