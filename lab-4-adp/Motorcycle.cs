using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4_adp
{
    public class Motorcycle : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Мотоцикл {Model} мчится со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Мотоцикл {Model} заправлен бензином.");
        }
    }
}
