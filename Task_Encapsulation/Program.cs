using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person("O", 14, "21.11.91");
            Console.WriteLine("Ad girin");
            string name = Console.ReadLine();
            person.SetNameLenth(name);
            Console.WriteLine("Yas girin");
            int age =int.Parse(Console.ReadLine());
            person.SetAge(age);
            Console.WriteLine("Dogum tarixiniz");
            Console.WriteLine(person.Birthday);
        }
    }
    class Person {
        private string _name;
        private int _age;
        public string Birthday;
        public Person(string name ,int age,string birthday)
        {  this._name= name; 
            this._age = age;
            this.Birthday = birthday;
            
        }
        public string GetName()
        {
           
            return _name;
           
            
        }

        public void SetNameLenth(string name) {

            if (name.Length > 2)
            {
                _name = name;
            }
                else
                {
                    Console.WriteLine("Az deyer girdiniz");
                }
            }

        
        
        public int GetAge()
        {
            return _age;


        }
        public void SetAge(int age)
        {
            if (age > 16)
            {
                _age = age;
            }
            else
            {
                Console.WriteLine("Yas 16dan asagidir");
            }
               
        }
    }
}
