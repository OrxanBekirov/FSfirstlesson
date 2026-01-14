using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackAcount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acount acount = new Acount("Orxan", "123", 1200);
            bool IsLogined = false;
            while (!IsLogined) {
                Console.WriteLine("Login daxil edin");
                string login = Console.ReadLine();
                Console.WriteLine("Parolu daxil edin");
                string password = Console.ReadLine();
                if (acount.Login(login, password))
                {
                    Console.WriteLine("Ugurlu giris");
                    acount.GetBalans();
                    Console.WriteLine("Cekeceyiniz Meblegi yazin");
                    decimal amount = decimal.Parse(Console.ReadLine());
                    acount.WithDraw(amount);
                    acount.GetBalans();
                }
                else
                {
                    Console.WriteLine("login ve parol yanlisdir");
                }
            }
        }
            

    }
    class Acount
    {
       public string _username;
        public string _password;
        private decimal balans;
        public Acount(string username,string password,decimal balans)
        {
             this.balans= balans;
            this._username = username;
            this._password = password;
        }
        public bool Login(string username,string password)
        {
            return _username == username && _password == password;
        }
        public void GetBalans()
        {
            Console.WriteLine("Hazirda olan balans" + balans);
        }
        public void WithDraw(decimal amount)
        {
            if (balans < 0)
            {
                Console.WriteLine("Mebleg dzugun deyil");
            }
            else if (balans < amount)
            {
                Console.WriteLine("Yeterli balans yoxdur");
            }
            else
            {
                balans -= amount;
                Console.WriteLine($"{amount} cixarildi");
                Console.WriteLine($"qalan balams{balans}");

            }
                


        }
    }
}
