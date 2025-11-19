using EmployeePolymorphismApp.Domain;
using System;

namespace EmployeePolymorphismApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var dev1 = new Developer(12345, "Sanya", 30000);
            var dev2 = new Developer(54321, "Sarvesh", 50000);
            var man1 = new Manager(67890, "Tanya", 40000);

            PrintSalaryInfo(dev1);
            PrintSalaryInfo(dev2);
            PrintSalaryInfo(man1);
        }

        static void PrintSalaryInfo(Employee emp)
        {
            //Console.WriteLine($"Job Role is: {emp.Role}");
            Console.WriteLine($"Employee Name is: {emp.Name}");
            Console.WriteLine($"Employee ID is: {emp.Id}");
            Console.WriteLine($"Basic Salary of the employee is: {emp.BasicSalary}");
            Console.WriteLine($"Total Salary of the employee is: {emp.CalculateSalary()}");

        }
    }
}
