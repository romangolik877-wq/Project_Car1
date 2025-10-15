using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp7
{
    public class Car1
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public Car1(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public void CarInfo()
        {
            Console.WriteLine($"{Brand} {Model}, Year: {Year}"); 
            Car1 Ford = new Car1("Ford", "Fiesta", 2019);
            Car1 Kamas = new Car1("Kamas", "Truck", 2016);
    }
        
    }
}

    


