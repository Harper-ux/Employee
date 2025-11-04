using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class CommissionEmployee : Employee
    {
        public decimal GrossSales { get; set; }
        public decimal CommissionRate { get; set; }

        public CommissionEmployee(string firstName, string lastName, string socialSecurityNumber, decimal grossSales, decimal commissionRate)
            : base(firstName, lastName, socialSecurityNumber)
        {
            GrossSales = grossSales;  
            CommissionRate = commissionRate;
        }

        public override decimal Earnings()
        {
            return GrossSales * CommissionRate;
        }

        public override string ToString()
        {
            return $"{base.ToString()}\nGross Sales: {GrossSales:C}\nCommission Rate: {CommissionRate:F2}";
        }
    }
}
