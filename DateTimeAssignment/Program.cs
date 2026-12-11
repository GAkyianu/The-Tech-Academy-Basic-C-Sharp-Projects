using System;

// Display the current date and time.
Console.WriteLine("Current date and time: " + DateTime.Now);

// Ask the user to enter a number of hours.
Console.WriteLine("Enter a number of hours:");

// Read the user's input and convert it to an integer.
int hours = Convert.ToInt32(Console.ReadLine());

// Add the entered number of hours to the current date and time.
DateTime futureTime = DateTime.Now.AddHours(hours);

// Display the future date and time.
Console.WriteLine("In {0} hours, the date and time will be: {1}", hours, futureTime);

// Pause the console so the user can read the output.
Console.ReadLine();