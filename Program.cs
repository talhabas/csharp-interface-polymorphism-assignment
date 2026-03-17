using System;

// Define an interface called IQuittable
interface IQuittable
{
    // This method does not return anything
    void Quit();
}

// Define the Employee class and implement the IQuittable interface
class Employee : IQuittable
{
    // Property for employee name
    public string Name { get; set; }

    // Implement the Quit() method from the interface
    public void Quit()
    {
        // Display a message when the employee quits
        Console.WriteLine("Employee has quit the job.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create an object of type IQuittable using polymorphism
        IQuittable employee = new Employee();

        // Call the Quit method
        employee.Quit();

        // Prevent console from closing immediately
        Console.ReadLine();
    }
}