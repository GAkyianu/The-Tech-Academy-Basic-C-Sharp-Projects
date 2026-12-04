using System;

// Main program class
class Program
{
    static void Main(string[] args)
    {
        // Create first employee object
        Employee employee1 = new Employee()
        {
            Id = 1,
            FirstName = "David",
            LastName = "Jones"
        };
        
        // Create second employee object
        Employee employee2 = new Employee()
        {
            Id = 1,
            FirstName = "Jane",
            LastName = "Smith"
        };

        // Compare employees using overloaded == operator
        bool areEqual = employee1 == employee2;

        // Display result to console
        Console.WriteLine("Are the employees equal? " + areEqual);

        // Pause console window
        Console.ReadLine();
    }
}