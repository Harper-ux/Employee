using System;
using Employee;

namespace EmployeeDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee[] employees = new Employee[3]
            {
                    new SalariedEmployee { WeeklySalary = 800.00M },
                    new HourlyEmployee { HourlyWage = 20.00M, HoursWorked = 45 },
                    new CommissionEmployee { Sales = 5000.00M, CommissionRate = 0.10M }
            };

            foreach (Employee emp in employees)
            {
                Console.WriteLine(emp);
                Console.WriteLine($"Earnings: {emp.Earnings():C}\n");
                Console.WriteLine(new string('-', 40));
            }
        }
    }
}