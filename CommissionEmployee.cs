using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class CommissionEmployee : Employee
    {
        public decimal Sales { get; set; }

        public decimal CommissionRate { get; set; }



        public CommissionEmployee(string fName, string lName, string ssn, decimal sales, decimal commissionRate)
            : base(fName, lName, ssn)
        {
            Sales = sales;
            CommissionRate = commissionRate;
        }

        public override decimal Earnings()
        {
            return Sales * CommissionRate;
        }

        public override string ToString()
        {
            return $"Commision Employee: {base.ToString()}\n" +
                   $"Sales: {Sales:C}; Commission Rate: {CommissionRate:F2}";
        }
    }
}
