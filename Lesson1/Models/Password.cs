using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lesson1.Models
{
    public class Password
    {
        public string password { get; set; }
        public int attempt = 3;
        public void CheckPassword()
        {
            while (attempt > 0)
            {
                Console.WriteLine("yeni parolu daxil edin");
                string checkpassword = Console.ReadLine();
                if (checkpassword.Length < 8)
                {
                    Console.WriteLine("parol 8 simvoldan kicik ola bilmez");
                }
                else if (!checkpassword.Any(char.IsUpper))
                {
                    Console.WriteLine("en azi bir boyuk herf olamlidi");
                }
                else if (!checkpassword.Any(char.IsLower))
                {
                    Console.WriteLine("en azi bir kicik herf olmalidir");
                }
                else if (!checkpassword.Any(char.IsDigit))
                {
                    Console.WriteLine("en azi bir reqem olamlidir");

                }
                else
                {
                    Console.WriteLine("Parol ugurla teyin olundu");
                    return;
                }

            }
        }
    }
}


