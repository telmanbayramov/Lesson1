using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class BankAccount
    {
        private string _userName = "telman";
        private string _password = "123456";
        private int _balance = 100; 

        public string UserName
        {
            get { return _userName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("adiniz boş ola bilmez");
                else
                    _userName = value;
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (value.Length < 6)
                    Console.WriteLine("minimum 6 simvol");
                else
                    _password = value;
            }
        }

        public int Balance
        {
            get { return _balance; }
            set
            {
                if (value < 0)
                    Console.WriteLine("menfi ola bilmez");
                else
                    _balance = value;
            }
        }
        public void Login()
        {
            int attempt = 3; 
            while (attempt > 0)
            {
                Console.WriteLine("username daxil edin");
                string inputUser = Console.ReadLine();

                Console.WriteLine("parolu daxil edin:");
                string inputPass = Console.ReadLine();

                if (inputUser == _userName && inputPass == _password)
                {
                    Console.WriteLine($"uğurla daxil oldunuz Balans: {_balance} AZN");
                    return; 
                }
                else
                {
                    attempt--;
                    Console.WriteLine($"parol ve ya istifadeçi adi sehvdir! Qalan cehd sayi: {attempt}");
                }

                if (attempt == 0)
                {
                    Console.WriteLine(" Sistem bloklandi.");
                }
            }
        }

        public void AddMoney(int amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($"{amount} AZN elave olundu balans: {_balance}");
            }
            else
            {
                Console.WriteLine("mebleg sifirdan boyuj olmalidi");
            }
        }
        public void WithdrawMoney(int amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= amount;
                Console.WriteLine($"{amount} AZN cixarildi  qalan balans: {_balance}");
            }
            else
            {
                Console.WriteLine("emeliyyat mumkun deyil  balans kifayet etmir!");
            }
        }
















        //private string userName;
        //private string password;
        //private decimal balance;
        //public string UserName
        //{
        //    get { return userName; }
        //    set
        //    { 

        //    }
        //}
        //public string Password
        //{
        //    get { return password; }
        //    set
        //    {
        //        if (value.Length < 6)
        //        {
        //            Console.WriteLine("parol minimum 6 simvol olmalidi");
        //        }
        //        else
        //        {
        //            password = value;
        //        }
        //    }
        //}
        //public int Balance
        //{
        //    get { return balance; }
        //    set
        //    {
        //        if (value < 0)
        //        {
        //            Console.WriteLine(" Balans menfi ola bilmez");
        //        }
        //        else
        //        {
        //            balance = value;
        //        }
        //    }
        //}
        //public BankAccount(string userName, string password, decimal balance)
        //{
        //    UserName = userName;
        //    Password = password;
        //    Balance = balance;
        //    s
        //}

        //public void ShowBalance()
        //{
        //    Console.WriteLine($"balans: {Balance} AZN");
        //}
    }
}





