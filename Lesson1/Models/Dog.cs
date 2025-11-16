using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Dog : Animal
    {
        public Dog(string name, int age):base(name,age)
        {
          
        }
        public void MakeSound()
        {
            Console.WriteLine($"{Name} adlı heyvan {Age} yaşındadır itdir");
        }
    }
}
