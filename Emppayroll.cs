using System;
using System.Runtime.Remoting.Channels;

namespace Employee_Payroll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select Type of Employee:");
            Console.WriteLine("1. FULL-TIME");
            Console.WriteLine("2. PART-TIME");
            Console.Write("Please enter your choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                fullTime f = new fullTime();
                f.adept();
                Console.WriteLine();
                f.dispdet();
                f.calsal();
            }
            else if (choice == 2)
            {
                partTime p = new partTime();
                p.adept();
                Console.WriteLine();
                p.dispdet();
                p.calsal();
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }

            Console.ReadKey();
        }
    }

    interface Ipayrol
    {
        void calsal();
    }

    class employee
    {
        // Public data members
        public int empnum;
        public string Name;
        public double bsaesal;

        public employee()
        {
            Console.WriteLine("***************************");
            Console.WriteLine("Employee Payroll System");
            Console.WriteLine("***************************");
        }

        // Accept employee details
        public void adept()
        {
            Console.Write("Enter Employee ID : ");
            empnum = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name : ");
            Name = Console.ReadLine();

            Console.Write("Enter Basic Salary : ");
            bsaesal = Convert.ToDouble(Console.ReadLine());
        }

        // Display employee details
        public void dispdet()
        {
            Console.WriteLine("\nEmployee Details");
            Console.WriteLine("----------------------");
            Console.WriteLine("Employee ID : " + empnum);
            Console.WriteLine("Employee Name : " + Name);
            Console.WriteLine("Basic Salary : " + bsaesal);
        }
    }

    // Full Time Employee
    class fullTime : employee, Ipayrol
    {
        public void calsal()
        {
            double da = bsaesal * 0.20;
            double hra = bsaesal * 0.50;
            double ma = bsaesal * 0.10;
            double pf = bsaesal * 0.35;
            int leave;
            Console.WriteLine("\nEmployee is a Full-Time Worker");
            Console.WriteLine("number of  leaves taken ?:");
            leave = Convert.ToInt32(Console.ReadLine());

            double netsal = (bsaesal + da + hra + ma) - pf;
            if (leave > 0)
            {

                double perdaysal = netsal / 30;
                double totalleaves = netsal - (perdaysal * leave);
                Console.WriteLine("The Employee has taken a leave and now his salary is : " + totalleaves);

            }
            else
            {


                Console.WriteLine("The employee did not take any leave so the net Net Salary is : " + netsal);
            }
        }
    }

    // Part Time Employee
    class partTime : employee, Ipayrol
    {
        public void calsal()
        {
            Console.WriteLine("\nEmployee is a Part-Time Worker");
            Console.WriteLine("Net Salary = " + bsaesal);
        }
    }
}
