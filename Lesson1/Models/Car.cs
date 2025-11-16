using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Car
    {
        private static int Id_count = 0;
        public int Id { get;  set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public double Speed { get; set; }

        public void NewCar(string name, string color, double speed)
        {
            Id_count++;
            Id=Id_count;
            Name = name;
            Color = color;
            Speed = speed;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Color: {Color}, Speed: {Speed} km/h");
        }

    }
}
