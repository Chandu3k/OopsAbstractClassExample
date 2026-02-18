using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsAbstractClassExample
{
    internal class PermanentEmployee : Employee
    {

        private double basicPay;
        private double hra;

        public PermanentEmployee(int Id, string Name, double BasicPay, double Hra) : base(Id, Name)
        {
            basicPay = BasicPay;
            hra = Hra;
        }
        public override double Salary { 
            get { return basicPay + hra; }
            set { basicPay = value; }
        }

        public override void CalculateSalary()
        {
            Console.WriteLine("Salary calculated: " + Salary);

        }
        public override void Work()
        {
                    Console.WriteLine("Permanent employee is working full-time");

        }
        public override void GiveBonus()
        {
            Console.WriteLine("Permanent employee received bonus+1000");
        }
    }
}
