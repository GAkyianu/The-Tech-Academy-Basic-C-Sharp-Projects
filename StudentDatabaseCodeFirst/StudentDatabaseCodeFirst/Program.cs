using System;

namespace StudentDatabaseCodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new StudentContext())
            {
                // Create one student
                var student = new Student
                {
                    FirstName = "Godfred",
                    LastName = "Akyianu"
                };

                // Add the student to the database
                db.Students.Add(student);

                // Save the student to the database
                db.SaveChanges();

                Console.WriteLine("Student added successfully!");
                Console.WriteLine("Student ID: " + student.StudentId);
                Console.WriteLine("Name: " + student.FirstName + " " + student.LastName);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}