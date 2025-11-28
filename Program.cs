using System;

class Program
{
    static void Main()
    {   // Coded by Gray-em Erezo :)
        // Display the welcome message to the user
        Console.WriteLine("Welcome to Gray-em Erezo's Package Express. Please follow the instructions below.");

        // This asks or Prompts the user to enter the package weight
        Console.WriteLine("Please enter the package weight:");
        // Read the user's input and convert it to an integer
        int weight = Convert.ToInt32(Console.ReadLine());

        // Check if the package weight is over the allowed limit (50)
        if (weight > 50)
        {
            // Display an error message if the package is too heavy
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            // End the program
            return;
        }

        // It asks or prompts the user to enter the package width
        Console.WriteLine("Please enter the package width:");
        int width = Convert.ToInt32(Console.ReadLine());

        // It asks or prompts the user to enter the package height
        Console.WriteLine("Please enter the package height:");
        int height = Convert.ToInt32(Console.ReadLine());

        // It asks or prompts the user to enter the package length
        Console.WriteLine("Please enter the package length:");
        int length = Convert.ToInt32(Console.ReadLine());

        // Check if the total dimensions exceed 50
        if (width + height + length > 50)
        {
            // Display an error message if the package is too big
            Console.WriteLine("Package too big to be shipped via Package Express.");
            // End the program
            return;
        }

        // Calculate the shipping quote:
        // Multiply the dimensions together, multiply by the weight, then divide by 100
        decimal quote = (width * height * length * weight) / 100m;

        // Display the shipping quote to the user, formatted as a dollar amount
        Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("F2"));

        // Thank the user for using the service
        Console.WriteLine("Thank you!");

        // Wait for the user to press enter before closing the console
        Console.ReadLine();
    }
}
