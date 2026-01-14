using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Class1
    {
      
            
    }
    class Acount
    {
        public string Username;
        public string Password;
        private decimal Balans;

        public Acount(string Username,string password)
        {
              this.Username = Username;
            this.Password = password;

        }
               

       
        public void Login(string username,string password)
        {
            if (username == "Orxan" && password =="12345")
            {
                Console.WriteLine("Giris ugurludur");

                    }
            else {
                Console.WriteLine("giris ugursuzdur");
            }
            
        }
        public void BalansArtir(decimal mount)
        {
            Balans += mount;
            Console.WriteLine($"balamn artilir {Balans}");
        }
        public void Pulcek(decimal mount)
        {
            Balans -= mount;
            Console.WriteLine($"Balansindan cixildi {Balans}");
        }
    }
}
