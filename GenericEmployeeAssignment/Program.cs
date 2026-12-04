using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create an Employee object that stores strings.
        Employee<string> stringEmployee = new Employee<string>();

        // Assign a list of strings to the Things property.
        stringEmployee.Things = new List<string>()
        {
            "Laptop",
            "Mouse",
            "Keyboard",
            "Monitor"
        };

        // Create an Employee object that stores integers.
        Employee<int> intEmployee = new Employee<int>();

        // Assign a list of integers to the Things property.
        intEmployee.Things = new List<int>()
        {
            10,
            20,
            30,
            40
        };

        // Display the string items.
        Console.WriteLine("String Employee Things:");

        foreach (string item in stringEmployee.Things)
        {
            Console.WriteLine(item);
        }

        // Create a blank line for readability.
        Console.WriteLine();

        // Display the integer items.
        Console.WriteLine("Integer Employee Things:");

        foreach (int item in intEmployee.Things)
        {
            Console.WriteLine(item);
        }

        // Keep the console window open.
        Console.ReadLine();
    }
}