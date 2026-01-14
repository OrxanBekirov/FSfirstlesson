using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Atm atm = new Atm("123");
            bool isPin = false;
            while (!isPin)
            {
                Console.WriteLine("Pin daxil edin");
                string pin = Console.ReadLine();
                atm.EnterPin(pin);
                Console.WriteLine("Cari balansiniz");
                atm.GetBalans();
                Console.WriteLine("Pul elave edin");
                decimal amount = decimal.Parse(Console.ReadLine());
                atm.PulElaveEt(amount);
                Console.WriteLine("Pul cixart");
                decimal amount1 = decimal.Parse(Console.ReadLine());
                atm.Pulcixart(amount1);

            }


            //        Dog dog = new Dog();
            //        dog.MakeSound();
            //        Cat cat = new Cat();
            //        cat.MakeSound();
            //    }
            //}
            //class Animal
            //{
            //    public string name;
            //    public string age;
            //    public  void MakeSound()
            //    {

            //    }
            //}
            //class Dog : Animal
            //{
            //      public override void MakeSound()
            //    {
            //        Console.WriteLine("hav hav");
            //    }
            //}
            //class Cat : Animal
            //{
            //    public override void MakeSound()
            //    {
            //        Console.WriteLine("mia mia");
            //    }
        }
    }
}
