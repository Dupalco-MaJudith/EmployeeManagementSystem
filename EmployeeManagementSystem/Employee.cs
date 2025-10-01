using EmployeeManagementSystem;
using System;

namespace EmployeeManagementSystem
{
    public interface IEmployee
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string Department { get; set; }
        string JobTitle { get; set; }
        decimal CalculateSalary();
        void DisplaySalary();
    }

    public abstract class Employee : IEmployee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string JobTitle { get; set; }
        public Employee(string firstName, string lastName, string department, string jobTitle)
        {
            FirstName = firstName;
            LastName = lastName;
            Department = department;
            JobTitle = jobTitle;
        }

        public abstract decimal CalculateSalary();
        public virtual void DisplaySalary()
        {
            Console.WriteLine("======= EMPLOYEE MANAGEMENT SYSTEM =======");
            Console.WriteLine("\n--- Employee Salary Information ---");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Job Title: {JobTitle}");
            Console.WriteLine($"Calculated Salary: {CalculateSalary():C}");
            Console.WriteLine("-----------------------------------");
        }
    }
}

public class FullTimeEmployee : Employee
{
    public decimal MonthlySalary { get; set; }

    public FullTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal monthlySalary)
        : base(firstName, lastName, department, jobTitle)
    {
        MonthlySalary = monthlySalary;
    }
    public override decimal CalculateSalary()
    {
        return MonthlySalary * 12;
    }
}

public class PartTimeEmployee : Employee
{
    public decimal RatePerHour { get; private set; }
    public int TotalHoursWorked { get; private set; }

    public PartTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)
        : base(firstName, lastName, department, jobTitle)
    {
        RatePerHour = ratePerHour;
    }

    public void AddHours(int hours)
    {
        TotalHoursWorked += hours;
    }
    public override decimal CalculateSalary()
    {
        return RatePerHour * TotalHoursWorked;
    }
    public override void DisplaySalary()
    {
        base.DisplaySalary();
        Console.WriteLine($"Hours Worked: {TotalHoursWorked}");
        Console.WriteLine($"Rate per Hour: {RatePerHour:C}");
        Console.WriteLine("-----------------------------------");
    }
}


public class Intern : Employee
{
    public decimal RatePerHour { get; private set; }
    public int TotalHoursWorked { get; private set; }

    public Intern(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)
        : base(firstName, lastName, department, jobTitle)
    {
        RatePerHour = ratePerHour;
    }
    public void AddHours(int hours)
    {
        TotalHoursWorked += hours;
    }
    public override decimal CalculateSalary()
    {
        return RatePerHour * TotalHoursWorked;
    }
    public override void DisplaySalary()
    {
        base.DisplaySalary();
        Console.WriteLine($"Hours Worked: {TotalHoursWorked}");
        Console.WriteLine($"Rate per Hour: {RatePerHour:C}");
        Console.WriteLine("-----------------------------------");
    }
}

public class ContractEmployee : Employee
{
    public decimal RatePerHour { get; private set; }
    public int TotalHoursWorked { get; private set; }

    public ContractEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)
        : base(firstName, lastName, department, jobTitle)
    {
        RatePerHour = ratePerHour;
    }
    public void AddHours(int hours)
    {
        TotalHoursWorked += hours;
    }
    public override decimal CalculateSalary()
    {
        return RatePerHour * TotalHoursWorked;
    }
    public override void DisplaySalary()
    {
        base.DisplaySalary();
        Console.WriteLine($"Hours Worked: {TotalHoursWorked}");
        Console.WriteLine($"Rate per Hour: {RatePerHour:C}");
        Console.WriteLine("-----------------------------------");
    }
}
