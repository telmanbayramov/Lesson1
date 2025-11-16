using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Atm    
    {
        public string Username = "telman";
        public int Balance = 1000;
        public int Pin = 1234;
        public int Attempt = 3;

        public void Start()
        {
            while (Attempt > 0)
            {
                Console.WriteLine("XOS GELMISINIZ!");
                Console.WriteLine("login daxil edin");
                string printUsername = Console.ReadLine();
                Console.WriteLine("pin daxil edin");
                int enteredPin = int.Parse(Console.ReadLine());
                if (enteredPin == Pin && printUsername == Username)
                {
                    Console.WriteLine("giris ugurludur");
                    Menyu();
                    return;

                }
                else
                {
                    Attempt--;
                    Console.WriteLine("login ve ya sifre yanlisdir cehd sayiniz:" + Attempt);
                    if (Attempt == 0)
                    {
                        Console.WriteLine("cehd sayiniz bitdi hesab bloklandi");
                    }
                }
            }

        }
        public void Menyu()
        {
            Console.WriteLine("1.balansi goster");
            Console.WriteLine("2.pul cixar");
            Console.WriteLine("3.pul elave et");
            Console.WriteLine("4.cixis");
            int secim = int.Parse(Console.ReadLine());
            if (secim == 1)
            {
                Console.WriteLine("balansiniz:" + Balance);
            }
            if (secim == 2)
            {
                Withdraw();
            }
            if (secim == 3)
            {
                Deposit();
            }
            if (secim == 4)
            {
                Console.WriteLine("cixis edildi");
                Console.Clear();
                Start();
                return;
            }
            
        }
        public void Withdraw()
        {
            Console.WriteLine("cixarmaq istediyiniz meblegi daxil edin");
            int amount = int.Parse(Console.ReadLine());
            if (amount > Balance)
            {
                Console.WriteLine("kifayet qeder mebleg yoxdur ");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine("emeliyyat ugurludur yeni balansiniz:" + Balance);
            }
        }
        public void Deposit()
        {
            Console.WriteLine("elave etmek istediyiniz meblegi daxil edin");
            int amount = int.Parse(Console.ReadLine());
            Balance += amount;
            Console.WriteLine("emeliyyat ugurludur yeni balansiniz:" + Balance);
        }
    }
}