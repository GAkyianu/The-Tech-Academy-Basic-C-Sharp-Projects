using System;

namespace ConstructorAssignment
{
    // This class represents a student.
    internal class Student
    {
        // Properties to store the student's details.
        public string Name { get; set; }
        public int Age { get; set; }

        // First constructor accepts the student's name.
        // It calls the second constructor and provides a default age.
        public Student(string name) : this(name, 18)
        {
            // Constructor chaining is performed using this().
        }

        // Second constructor accepts the student's name and age.
        public Student(string name, int age)
        {
            // Assign the supplied values to the properties.
            Name = name;
            Age = age;
        }
    }
}