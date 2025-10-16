using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    internal class Car : IDriveable
    {
        public void Drive()
        {
            Console.WriteLine("The car is driving.");
        }
    }
}
