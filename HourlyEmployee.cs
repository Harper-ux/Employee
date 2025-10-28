using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class HourlyEmployee
    {
        public decimal HourlyWage { get; set; }
        public decimal HoursWorked { get; set; }

        public HourlyEmployee(decimal hourlyWage, decimal hoursWorked)
        {
            HourlyWage = hourlyWage;
            HoursWorked = hoursWorked;
        }

        public override decimal Earnings()
        {
            if (HoursWorked <= 40)
                return HourlyWage * HoursWorked;
            else
                return (HourlyWage * 40) + ((HoursWorked - 40) * HourlyWage * 1.5M);
        }
        public override string ToString()
        {
            return $"Hourly Employee: {base.ToString()}\n" +
                   $"Hourly Wage: {HourlyWage:C}\n" +
                   $"Hours Worked: {HoursWorked:F2}";
        }

    }
}
