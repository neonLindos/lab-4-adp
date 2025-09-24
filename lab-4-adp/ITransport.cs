using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4_adp
{
    public interface ITransport
    {
        string Model { get; set; }
        int Speed { get; set; }
        void Move();
        void FuelUp();
    }

}
