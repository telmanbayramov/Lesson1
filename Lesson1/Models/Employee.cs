using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Employee
    {
        public string FullName;
        public string Position;
        public int Salary;
        public Employee(string a, string b, int maas)
        {
            FullName = a;
            Position = b;
            Salary = maas;

        }
        public double GetBalance()
        {
            return Salary;
        }
        public void IncreaseSalary()    
        {

            if (Position.ToLower() == "hr")
            {
                Salary = Salary + Salary * 10 / 100;
            }
            else if (Position.ToLower() == "developer")
            {
                Salary = Salary + Salary * 20 / 100;
            }
        }
    }
}
