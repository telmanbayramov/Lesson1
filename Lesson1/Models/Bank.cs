using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Bank
    {
        public string Username;
        public string Password;
        public int Balance;
        public Bank(string login, string parol, int balans)
        {
            Username = login;
            Password = parol;
            Balance = balans;
        }
        public bool Login()
        {
            while (true)
            {
                Console.Write("Username daxil edin: ");
                string login = Console.ReadLine();
                Console.Write("Password daxil edin: ");
                string parol = Console.ReadLine();
                if (login == Username && parol == Password)
                {
                    Console.WriteLine("Giris etdiniz balansiniz bu qederdir" + " " + Balance);

                    return true;
                }
                else
                {
                    Console.WriteLine("Username ve ya Password yalnisdir. tekrar cehd edin");
                }
            }
        }
        public void ReBalance(int amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Pul cixildi: {amount}. Qalan balans: {Balance}");
            }
            else
            {
                Console.WriteLine("kifayet qeder mebleg yoxdur");
            }
        }
    }
}
