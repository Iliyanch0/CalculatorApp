using System;

namespace GitExercise
{
    public class Startup
    {
        private const string Password = "abcd1234";

        private static bool CheckCredentials()
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();
            Console.Clear();

            return password == Password;
        }

        public static void Main()
        {
            Console.WriteLine("Console Calculator App");
            Console.WriteLine(new string('-', 15));

            Console.Write("a = ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("b = ");
            double b = double.Parse(Console.ReadLine());

            Console.WriteLine("Choose option:");

            foreach (string option in OptionsManager.OptionsList)
            {
                Console.WriteLine(option);
            }

            Console.Write("Option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "a":
                    OptionsManager.Add(a, b);
                    break;

                case "s":
                    OptionsManager.Subtract(a, b);
                    break;

                case "m":
                    OptionsManager.Multiply(a, b);
                    break;

                case "pow":
                    OptionsManager.Power(a, b);
                    break;

                case "log":
                    OptionsManager.Log(a, b);
                    break;

                case "fact":
                    OptionsManager.Factorial(a, b);
                    break;
            }

            Console.ReadKey(true);
        }
    }
}