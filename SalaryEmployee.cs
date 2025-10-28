using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class SalariedEmployee : Employee

    {
        public decimal WeeklySalary { get; set; }
        public SalariedEmployee(string fName, string lName, string ssn, decimal weeklySalary)
            : base(fName, lName, ssn)
        {
            WeeklySalary = weeklySalary;
        }
        public override decimal Earnings()
        {
            return WeeklySalary;
        }
        public override string ToString()
        {
            return $"Salaried Employee: {base.ToString()}\n" +
                   $"Weekly Salary: {WeeklySalary:C}";
        }
    }
}
