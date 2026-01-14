using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Class1
    {
       
    }
    class Atm
    {
        public string _pin;
        public decimal _balans;
        public Atm(string pin,decimal balans=0)
        {
            this._pin = pin;
            this._balans=balans;
        }
        public void EnterPin(string pin)
        {
            bool isPin = false;
             
                if (pin == _pin)
                {
                    Console.WriteLine("Ugurlu giris");

                }
                else
                {
                    Console.WriteLine("pin yanlisdir");
                }
            }
        
        public void GetBalans() {
            Console.WriteLine($"Hazirda olan balans:{_balans}");
        }
        public void Pulcixart( decimal amount)
        {
            _balans -= amount;
            Console.WriteLine($"Balansdan {amount} cixarildi.Hazirki balans {_balans}");
        }
        public void PulElaveEt(decimal amount)
        {
            _balans += amount;
            Console.WriteLine($"Balansdan {amount} Elave edildi.Hazirki balans {_balans}");
        }
    }
}
