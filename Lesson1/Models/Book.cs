using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Book:Product
    {
        public string Genre { get; set; }
        public Book(int price, int count, int no, string name, string genre) : base(price, count, no, name)
        {
            Genre = genre;
        }
        public void Show()
        {
            Console.WriteLine($"no->{No}");
            Console.WriteLine($"ad->{Name}");
            Console.WriteLine($"qiymet->{Price}");
            Console.WriteLine($"say->{Count}");
            Console.WriteLine($"janr->{Genre}");
        }
    }
}
