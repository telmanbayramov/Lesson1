using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Galery : Car
    {
        public int Id { get; set; }
        public Car[] Cars;

        public void AddCar(Car car)
        {
            Array.Resize(ref Cars, Cars.Length + 1);
            Cars[Cars.Length - 1] = car;
        }
       
        public Car[] GetAllCars()
        {
            return Cars;
        }
        public Car FindCarById(int id)
        {
            foreach (var car in Cars)
            {
                if (car.Id == id)
                {
                    return car;
                }
            }
            return null;
        }
        public Car[] FindCarsBySpeedInterval(double minSpeed, double maxSpeed)
        {
            Car[] result = new Car[0];
            foreach (var car in Cars)
            {
                if (car.Speed >= minSpeed && car.Speed <= maxSpeed)
                {
                    Array.Resize(ref result, result.Length + 1);
                    result[result.Length - 1] = car;
                }
            }
            return result;
        }
    }
}
