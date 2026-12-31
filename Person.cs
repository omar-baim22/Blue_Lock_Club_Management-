using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Console;
namespace blolok_club
{
    internal abstract class Person:Base
    {
       


        string FullName;
        string Gender;
        int Age;
        string Nationality;
        string Phone;
        string Email;
        float Salary;

        public Person()
        {
        }

        public void setdata(string fullName, string gender, int age, string nationality, string phone, string email, float salary)
        {
            FullName = fullName;
            Gender = gender;    
            Age = age;
            Nationality = nationality;
            Phone = phone;
            Email = email;
            Salary = salary;
        }

        public void setdata(string name)
        {
           setFullName(name);
           setGender(name);
           setAge(name);
           setNationality(name);
           setPhone(name);
           setEmail(name);
           setSalary(name);
        }
        public   void Display(string name)
        {
            Console.WriteLine($"\n-----The {name}'s information-----");
           
            Console.WriteLine($"Full name:{FullName}.");
            Console.WriteLine($"Gender:{Gender}.");
            Console.WriteLine($"Age:{Age}.");
            Console.WriteLine($"Nationality:{Nationality}.");
            Console.WriteLine($"PhoneNumber:{Phone}.");
            Console.WriteLine($"Email:{Email}.");
            Console.WriteLine($"Salary:${Salary}.");
        }

        public void setFullName(string name) 
        {
            Console.WriteLine($"Enter the {name}'s full name");
            FullName = ReadLine();
        }
        public string getFullName() { return FullName; }

        public void setGender(string name) 
        {
            Console.WriteLine($"Enter the {name}'s gender: ");
            Gender = ReadLine();
        }
        public string getGender() { return Gender; }

        public void setAge(string name) 
        {
            Console.WriteLine($"Enter the {name}'s age: ");
            check(out Age);
        }
        public int getAge() { return Age; }

        public void setNationality(string name)
        {
            Console.WriteLine($"Enter the {name}'s nationality: ");
           Nationality  = ReadLine();
        }
        public string getNationality() { return Nationality; }

        public void setPhone(string name) 
        {
            Console.WriteLine($"Enter the {name}'s phoneNamber: ");
            Phone = ReadLine();
        }
        public string getPhone() { return Phone; }

        public void setEmail(string name)
        {
            Console.WriteLine($"Enter the {name}'s email: ");
            Email = ReadLine();
        }
        public string getEmail() { return Email; }

        public void setSalary(string name) 
        {
            Console.WriteLine($"Enter the {name}'s salary: ");
            while (true)
            {
                check(out Salary);
                if(Salary>=0)break;
                wrong();
            }
            
        }
        public float getSalary() { return Salary; }
    

    }
}
