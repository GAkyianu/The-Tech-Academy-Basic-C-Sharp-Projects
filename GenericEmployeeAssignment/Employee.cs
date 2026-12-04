using System.Collections.Generic;

// Generic Employee class that can work
// with different data types.
public class Employee<T>
{
    // Stores a list of items
    // matching the generic type.
    public List<T> Things { get; set; }
}