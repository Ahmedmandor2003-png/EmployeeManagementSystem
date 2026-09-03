using System;
using System.Collections.Generic;

// Employee class to represent an employee
class Employee
{

    // Properties of the Employee class
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public string Department { get; set; }
    public string Country { get; set; }
    public string PhoneNumber { get; set; }

    public Contract Contract { get; set; }


    // Constructor to initialize the employee object
    public Employee(int id, string name, int age, decimal salary, string department, string country, string phoneNumber,Contract Contract)
    {
        Id = id;
        Name = name;
        Age = age;
        Salary = salary;
        Department = department;
        Country = country;
        PhoneNumber = phoneNumber;
        Contract = Contract;
    }

    // Method to display employee information
    public void DisplayInfo()
    {
        Console.WriteLine($"Employee ID: {Id}");
        Console.WriteLine($"Employee Name : {Name}");
        Console.WriteLine($"Employee Age : {Age}");
        Console.WriteLine($"Employee Salary : {Salary:C}");
        Console.WriteLine($"Employee Department : {Department}");
        Console.WriteLine($"Employee Country : {Country}");
        Console.WriteLine($"Employee Phone Number : {PhoneNumber}");
        Console.WriteLine($"Employee Contract : {Contract}");
    }

}

enum Contract
{
    FullTime,
    PartTime,
    Casual,
    Freelance

}

// DataForEmployee class to manage employee data
class DataForEmployee
{
    // Method to create and return a list of employees


    static void Main()

    {
        // Create a list of employees
        List<Employee> employees = new List<Employee>
        {
            new Employee(1,"Ahmed Khalf",22,50000, "IT", "Egypt", "1234567890",Contract.Freelance),
            new Employee(2,"Ali Ahmed",33,6000, "HR", "Saudi Arabia", "0987654321",Contract.PartTime),
            new Employee(3,"Sara Ali",29,7000, "Finance", "UAE", "1122334455",Contract.FullTime),
            new Employee(4,"Mohamed Hassan",44,8000,"Team Lead", "Egypt", "5566778899",Contract.Freelance),
            new Employee(5,"Fatma Mohamed",31,9000, "Marketing", "Kuwait", "9988776655",Contract.Freelance),
            new Employee(6,"Omar Khaled",27,10000, "Sales", "Qatar", "4433221100",Contract.PartTime),
            new Employee(7,"Laila Ahmed",35,11000, "Technical Support", "Bahrain", "3322110099",Contract.Casual),
            new Employee(8,"Ahmed Omar",28,12000, "Frontend Developer", "Egypt", "2211009988",Contract.Freelance),
            new Employee(9,"Yousef Ahmed", 22,20000,"General Manager", "Egypt", "52627627262",Contract.FullTime)

        };

       
        while (true)
        {

            Console.Write("Enter Employee ID To Search : ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int searchId))
            {
                Console.WriteLine("Invalid ID. Please enter a valid integer.");
                continue;
            }

            bool found = false;


            // Display information of all employees
            foreach (Employee emp in employees)
            {

                if (emp.Id == searchId)
                {
                    emp.DisplayInfo();
                    found = true;
                    break;
                }


            }
            if (!found)
            {
                Console.WriteLine("Employee not found.");
            }

            //Console.ReadLine();

        }


   
    }
}

