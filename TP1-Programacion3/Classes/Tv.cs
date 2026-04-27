using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    internal class Tv : Product
    {

        private double inches;
        private string screenType;

        public Tv(string name, double price, int stock, double inches, string screenType) : base(name, price, stock)
        {
            this.inches = inches;
            this.screenType = screenType;  
        }
    }
}
