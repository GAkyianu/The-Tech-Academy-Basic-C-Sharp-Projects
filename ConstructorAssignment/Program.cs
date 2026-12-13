using System;

namespace ConstructorAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a constant string that cannot be changed.
            const string companyName = "Godfred's Tech Academy";

            // Display the company name in the console.
            Console.WriteLine("Welcome to " + companyName);
            // Create a variable using var. C# automatically determines its data type.
            var studentName = "Godfred";

            // Display the student's name.
            Console.WriteLine("Student Name: " + studentName);
            // Create a Student object using the first constructor.
            // This automatically calls the second constructor.
            Student student1 = new Student(studentName);

            // Display the student's name and default age.
            Console.WriteLine("Student: " + student1.Name);
            Console.WriteLine("Age: " + student1.Age);
        }
    }
}
