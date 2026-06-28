using System;

// Define an interface named IQuittable.
interface IQuittable
{
    // Declare a Quit method.
    void Quit();
}

// Employee class implements the IQuittable interface.
class Employee : IQuittable
{
    // Employee ID property.
    public int Id { get; set; }

    // Employee first name property.
    public string FirstName { get; set; }

    // Employee last name property.
    public string LastName { get; set; }

    // Implement the Quit method.
    public void Quit()
    {
        Console.WriteLine($"{FirstName} {LastName} has quit the company.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create an Employee object using the interface type.
        IQuittable employee = new Employee
        {
            Id = 1,
            FirstName = "John",
            LastName = "Smith"
        };

        // Call the Quit method.
        employee.Quit();

        // Keep the console window open.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
