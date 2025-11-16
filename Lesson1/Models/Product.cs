using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Product
    {
        private int price {  get; set; }
        private int count {  get; set; }
        public int No { get; set; }
        public string Name { get; set; }  
        public int Price 
        { 
            get { return price; } 
            set 
            { 
                if (value < 0)
                {
                    Console.WriteLine("qiymet menfi ola bilmez");
                }
                price = value; 
            }
        }
        public int Count 
        { 
            get { return count; } 
            set 
            { 
                if (value < 0)
                {
                    Console.WriteLine("say menfi ola bilmez");
                }
                count = value; 
            }
        }
        public Product(int price,int count,int no,string name)
        {
            Price = price;
            Count = count;
            No = no;
            Name = name;
        }
    }
}
