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
            while (true)
            {
                Console.Clear();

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

                    case "dr":
                        OptionsManager.DivideRemainder(a, b);
                        break;

                    case "ex":
                        Console.Clear();
                        Console.WriteLine("Goodbye!");
                        Console.ReadKey(true);
                        return;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
            }
        }
    }
}