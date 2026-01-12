using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_CalcualatingTotalSalary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //in console application program exceution is starts from main method.
            Employee empObj = new Employee();
            empObj.SetValues();
            empObj.CalTotalSal();
            empObj.DisplayTotal();
            Console.ReadLine();
        }
    }
}
