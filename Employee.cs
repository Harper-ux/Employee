using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public abstract class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SSN { get; set; }

        public Employee (string firstName, string lastName, string sSN)
        {
            FirstName = firstName;
            LastName = lastName;
            SSN = sSN;
        }
        public abstract decimal Earnings();

        public override string ToString()
        {
            return $"{FirstName} {LastName}\nSSN: {SSN}";
        }

    }
}
