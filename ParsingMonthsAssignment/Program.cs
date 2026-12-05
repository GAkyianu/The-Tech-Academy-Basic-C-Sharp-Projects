using System;
namespace ParsingMonthsAssignment
{
    class Program
    {
        // Enum containing all months of the year
        public enum Months
        {
            January,
            February,
            March,
            April,
            May,
            June,
            July,
            August,
            September,
            October,
            November,
            December
        }
        static void Main(string[] args)
        {
            // Used to keep asking for input until a valid month is entered
            bool isValid = false;

            while (!isValid)
            {
                try
                {
                    // Ask the user to enter a month
                    Console.WriteLine("Enter the current month:");

                    // Store the user's input
                    string monthInput = Console.ReadLine();

                    // Convert the user's input to a Months enum value
                    Months month = (Months)Enum.Parse(typeof(Months), monthInput, true);

                    // Display the month entered by the user
                    Console.WriteLine("You entered: " + month);

                    // End the loop because valid input was entered
                    isValid = true;
                }
                catch (ArgumentException)
                {
                    // Display an error message if the input is not a valid month
                    Console.WriteLine("Please enter an actual month of the year.");
                }

            }
            Console.ReadLine();
        }
    }
}
            

