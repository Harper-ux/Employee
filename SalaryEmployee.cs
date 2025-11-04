using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class SalaryEmployee : Employee
    {
        public decimal WeeklySalary { get; set; }
        public SalaryEmployee(string firstName, string lastName, string socialSecurityNumber, decimal weeklySalary)
            : base(firstName, lastName, socialSecurityNumber)
        {
            WeeklySalary = weeklySalary;
        }
        public override decimal Earnings() => WeeklySalary;

        public override string ToString()
        {
            return $"Salary Employee: {base.ToString()}" +
                   $"\nWeekly Salary: {WeeklySalary:C}";
        }
    }
}
