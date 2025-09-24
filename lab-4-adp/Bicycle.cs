using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4_adp
{
    public class Bicycle : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Велосипед {Model} движется со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Велосипед {Model} не требует топлива – только силы ног.");
        }
    }
}
