using System;

// Defines the Employee class
public class Employee
{
    // Employee identification number
    public int Id { get; set; }

    // Employee first name
    public string FirstName { get; set; }

    // Employee last name
    public string LastName { get; set; }

    // Overloads the == operator
    // Compares employees based on Id
    public static bool operator ==(Employee emp1, Employee emp2)
    {
        return emp1.Id == emp2.Id;
    }

    // Overloads the != operator
    // Required whenever == is overloaded
    public static bool operator !=(Employee emp1, Employee emp2)
    {
        return emp1.Id != emp2.Id;
    }

    // Overrides Equals method
    public override bool Equals(object obj)
    {
        Employee employee = obj as Employee;

        if (employee == null)
        {
            return false;
        }

        return this.Id == employee.Id;
    }

    // Overrides GetHashCode method
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}