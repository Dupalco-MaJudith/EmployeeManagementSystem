
using EmployeeManagementSystem;

public class Program
{
    public static void Main(string[] args)
    {
        IEmployee fullTime = new FullTimeEmployee("Ma. Judith", "Dupalco", "Engineering", "Software Engineer", 5000);
        fullTime.DisplaySalary();

        var partTime = new PartTimeEmployee("Richel", "Tenerife", "HR", "Assistant", 50);
        partTime.AddHours(120);
        partTime.DisplaySalary();

        var intern = new Intern("Jonalyn", "Subion", "Finance", "Intern", 15);
        intern.AddHours(100);
        intern.DisplaySalary();

        var contract = new ContractEmployee("Trisha Joyce", "Montante", "Marketing", "Consultant", 80);
        contract.AddHours(200);
        contract.DisplaySalary();
    }
}

