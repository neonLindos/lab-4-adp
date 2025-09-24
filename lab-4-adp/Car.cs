using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4_adp
{
    public class Car : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Автомобиль {Model} едет со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Автомобиль {Model} заправлен бензином.");
        }
    }
}
