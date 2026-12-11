using System;
using System.IO;

namespace InputAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Define the file name that will store the user's number.
            string filePath = "UserNumber.txt";

            // Ask the user to enter a number.
            Console.WriteLine("Please enter a number:");

            // Read the user's input and store it in a variable.
            string userInput = Console.ReadLine();

            // Write the user's input to the text file.
            File.WriteAllText(filePath, userInput);

            // Read the contents of the text file and store it in a variable.
            string fileContents = File.ReadAllText(filePath);

            // Display the contents of the text file to the user.
            Console.WriteLine("The number stored in the text file is:");
            Console.WriteLine(fileContents);

            // Pause the program and wait for the user to press a key before closing.
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}