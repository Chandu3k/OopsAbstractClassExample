using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsAbstractClassExample
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(Employee.companyName);
            Console.WriteLine(Employee.companyAddress);
            Employee emp = new PermanentEmployee(101, "Chandu", 30000, 8000);
            emp.Display();
            emp.CalculateSalary();
            emp.Work();
            emp.GiveBonus();
            Console.ReadLine();
        }
    }
}
