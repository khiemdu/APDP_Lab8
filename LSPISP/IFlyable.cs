using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    internal class Airplane : IDriveable, IFlyable
    {
        public void Drive()
        {
            Console.WriteLine("Airplane is taxiing on the runway");
        }
        public void Fly()
        {
            Console.WriteLine("Airplane is flying");
        }
    }
}
