using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
namespace blolok_club
{
    internal class Employee : Person
    {
        static int ID;
        int id;
        string JobTitle;
        string Department;

        public Employee(string fullName, string gender, int age, string nationality, string phone, string email, float salary,string jobtitel,string department)
        {
            setdata(fullName, gender, age, nationality, phone, email, salary);
            JobTitle = jobtitel;
            Department = department;
            ID++;
            id = ID;
        }

        public Employee()
        {
            ID++;
            id = ID;
            setdata("employee");
            setJobTitle();
            setDepartment();
            
        }
        public int GetId() { return id; }
        public Employee(string jobTitle, string department)
        {
            ID++;
            id = ID;
            JobTitle = jobTitle;
            Department = department;
        }

        public override void Display()
        {
            base.Display("employee");
            Console.WriteLine($"ID:{id}.");
            Console.WriteLine($"Job Title : {JobTitle}.");
            Console.WriteLine($"Department  : {Department}.");
        }

        public void setJobTitle()
        {
            Console.WriteLine("Enter the employee's job titele:");
            JobTitle = ReadLine();
        }
        public string getJobTitle() { return JobTitle; }

        public void setDepartment( )
        {
            Console.WriteLine("Enter the employee's department:");
            Department = ReadLine(); 
        }
        public string getDepartment() { return Department; }
    }
}
