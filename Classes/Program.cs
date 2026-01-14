using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acount acount = new Acount("Orxan", "12345");
            acount.Login("Orxan","12345");
            acount.BalansArtir(1200);
            acount.Pulcek(450);
            Employee employee = new Employee("Orxan", "HR", 1200);

            employee.increaseSalry();
            //Student student = new Student();
            //student.name= "Orxan";
            //student.surname = "Bekiorv";
            //student.Id = 1;
            //Console.WriteLine(student.name);
        }
        //class Student
        //{          
        //    public int Id;
        //    public string name;
        //    public string surname;

        //}
        class Employee
        {
            public string FullName;
            public string Position;
            public decimal salary;
            public Employee(string FullName, string Position, decimal salary)
            {
                this.FullName = FullName;
                this.Position = Position;
                this.salary = salary;

            }
            public void increaseSalry()
            {

                decimal oldSalary = salary;
                if (Position == "HR")
                {

                    salary = salary + (salary * 0.2m);
                    Console.WriteLine($"{oldSalary}:artilaraq:{salary}");
                }
                else if (Position == "Developer")
                {
                    salary = salary + (salary * 0.1m);
                    Console.WriteLine($"{salary}artilaraq{salary}");
                }
            }

            public decimal getSalary(decimal  salary)
            {
                return this.salary;
            }

        }
    }
}