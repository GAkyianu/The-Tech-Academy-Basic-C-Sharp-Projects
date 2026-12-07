using System;
using System.Collections.Generic;
using System.Linq;

namespace LambdaAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a list of employees
            List<Employee> employees = new List<Employee>()
        {
            new Employee() { Id = 1, FirstName = "Joe", LastName = "Smith" },
            new Employee() { Id = 2, FirstName = "Joe", LastName = "Brown" },
            new Employee() { Id = 3, FirstName = "Mary", LastName = "Jones" },
            new Employee() { Id = 4, FirstName = "John", LastName = "Taylor" },
            new Employee() { Id = 5, FirstName = "Sarah", LastName = "Wilson" },
            new Employee() { Id = 6, FirstName = "David", LastName = "Miller" },
            new Employee() { Id = 7, FirstName = "Emma", LastName = "White" },
            new Employee() { Id = 8, FirstName = "Peter", LastName = "Green" },
            new Employee() { Id = 9, FirstName = "James", LastName = "Clark" },
            new Employee() { Id = 10, FirstName = "Lucy", LastName = "Hall" }
        };

            // Create a new list to store employees named Joe
            List<Employee> joeEmployees = new List<Employee>();

            // Loop through every employee in the employee list
            foreach (Employee employee in employees)
            {
                // Check whether the employee's first name is Joe
                if (employee.FirstName == "Joe")
                {
                    // Add matching employee to the Joe list
                    joeEmployees.Add(employee);
                }
            }

            // Create a list of employees named Joe using a lambda expression
            List<Employee> joeLambda =
                employees.Where(x => x.FirstName == "Joe").ToList();

            // Create a list of employees with ID greater than 5
            List<Employee> employeesOverFive =
                employees.Where(x => x.Id > 5).ToList();

            // Display employees named Joe
            Console.WriteLine("Employees named Joe:");

            foreach (Employee employee in joeLambda)
            {
                Console.WriteLine($"{employee.Id} {employee.FirstName} {employee.LastName}");
            }

            Console.WriteLine();

            // Display employees with ID greater than 5
            Console.WriteLine("Employees with ID greater than 5:");

            foreach (Employee employee in employeesOverFive)
            {
                Console.WriteLine($"{employee.Id} {employee.FirstName} {employee.LastName}");
            }

            // Wait for user input before closing
            Console.ReadLine();


        }
    }
}
