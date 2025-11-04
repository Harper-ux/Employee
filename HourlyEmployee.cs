using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class HourlyEmployee : Employee
    {
        public decimal HourlyWage { get; set; }
        public int HoursWorked { get; set; }

        public HourlyEmployee(string firstName, string lastName, string sSN, decimal hourlyWage, int hoursWorked)
            : base(firstName, lastName, sSN)
        {
            HourlyWage = hourlyWage;
            HoursWorked = hoursWorked;
        }

        public override decimal Earnings()
        {
            if (HoursWorked <= 40)
            {
                return HourlyWage * HoursWorked;
            }
            else
            {
                return (40 * HourlyWage) + ((HoursWorked - 40) * HourlyWage * 1.5m);
            }
        }

        public override string ToString()
        {
            return $"Hourly Employee: {base.ToString()}\nHourly Wage: {HourlyWage:C}\nHours Worked: {HoursWorked}";
        }
    }
}
