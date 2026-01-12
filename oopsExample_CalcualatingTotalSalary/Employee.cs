using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_CalcualatingTotalSalary
{
    internal class Employee
    {
        int empno;//instance variables or class variles or non static variables.
        string empname;
        double bssal;
        double da;
        double hra;
        double tsal;
        //below is the void method.void method doen't return any value.
        //except void remaing all datatypes will the return the data from method.
        public void SetValues()
        {//SetValues namining convenion is assign the datato variables
            Console.WriteLine("Enter employee number");
            empno = int.Parse(Console.ReadLine());//empno=100  (this is direct way assign the data)
            Console.WriteLine("Enter employee name");
            empname = Console.ReadLine();//by using console.readline we are reading the data from command prompt dynamically.
            Console.WriteLine("Enter employee basic salary");
            bssal = double.Parse(Console.ReadLine());
            //assign the data to instance variable like above.
        }
        public void CalTotalSal()
        {
            da = 0.2 * bssal;
            hra = 0.4 * bssal;
            tsal = da + hra + bssal;//here we are addding da+hra+bsal and assign to total salary.
        }
        public void DisplayTotal()
        {
            Console.WriteLine("Employee number is : " + empno);
            Console.WriteLine("Employee name is : " + empname);
            Console.WriteLine("total sal is : " + tsal);
        }
    }
}