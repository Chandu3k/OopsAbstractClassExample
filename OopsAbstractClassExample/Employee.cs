using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsAbstractClassExample
{
    abstract class Employee : IBonus
    {
        //Instance Variables
        protected int empId;
        private string empName;

        public const string companyName = "Techno";
        public const string companyAddress = "Bangalore";

        //Constructor
        public Employee(int Id, string Name)
        {
            empId = Id;
            empName = Name;
            Console.WriteLine("Employee Constructor Called");
        }
        //Normal Property
        public string EmpName
        {
            get { return empName; }
            set { empName = value; }
        }
        //Abstract Property
        public abstract double Salary { get; set; }

        //NORMAL METHOD
        public void Display()
        {
            Console.WriteLine($"Id: {empId}, Name: {empName}");
        }

        //VIRTUAL  Method - can be overridden in derived class but not mandatory
        public virtual void Work()
        {
            Console.WriteLine("Employee is working");

        }
        //Abstract Method
        public abstract void CalculateSalary();

        // Interface method(can be abstract or implement)
        public abstract void GiveBonus();

    }
}
