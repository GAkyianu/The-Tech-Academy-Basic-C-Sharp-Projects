using System;

class Program
{
    static void Main(string[] args)
    {
        // Ask the user to enter their age.
        Console.WriteLine("Please enter your age:");

        try
        {
            // Read the user's input and convert it to an integer.
            int age = Convert.ToInt32(Console.ReadLine());

            // Check if the age is zero or negative.
            if (age <= 0)
            {
                // Throw an exception for an invalid age.
                throw new ArgumentOutOfRangeException(
                    nameof(age), "Age must be greater than zero.");
            }

            // Get the current year.
            int currentYear = DateTime.Now.Year;

            // Calculate the user's approximate birth year.
            int birthYear = currentYear - age;

            // Display the calculated birth year.
            Console.WriteLine("You were born in approximately " + birthYear);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            // Display a specific error message for zero or negative ages.
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (Exception)
        {
            // Handle any other exception with a general error message.
            Console.WriteLine("An error occurred. Please enter a valid age.");
        }

        // Keep the console window open until the user presses Enter.
        Console.ReadLine();
    }
}