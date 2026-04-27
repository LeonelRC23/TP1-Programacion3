using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    internal class Refrigerator : Product
    {
        private double capacity;
        private string type;

        public Refrigerator(string name, double price, int stock, double capacity, string type) : base(name, price, stock)
        {
            this.capacity = capacity;
            this.type = type;
        }

    }
}
