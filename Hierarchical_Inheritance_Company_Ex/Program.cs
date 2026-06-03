using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hierarchical_Inheritance_Company_Ex
{
    class Company
    {
        public void CompanyDetails()
        {
            Console.WriteLine("Company Name: TCS Technologies");
        }
    }


    class Employee : Company
    {
        public void EmployeeDetails()
        {
            Console.WriteLine("Employee Name: Anil Kumar");
            Console.WriteLine("Employee ID: 881234");
        }
    }


    class HeadOffice : Company
    {
        public void HeadOfficeDetails()
        {
            Console.WriteLine("Head Office Location: Hyderabad");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.CompanyDetails();
            emp.EmployeeDetails();

            Console.WriteLine();

            HeadOffice ho = new HeadOffice();
            ho.CompanyDetails();
            ho.HeadOfficeDetails();

            Console.ReadLine();


        }
    }
}
