using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    internal class WashingMachine : Product
    {
        private double loadCapacity;
        private string type;
        public WashingMachine(string name, double price, int stock, double loadCapacity, string type) : base(name, price, stock)
        {
            this.loadCapacity = loadCapacity;
            this.type = type;
        }
    }
}
