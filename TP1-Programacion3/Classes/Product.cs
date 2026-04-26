using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    abstract class Product
    {
        private int Id;
        private string Name;
        private double Price;
        private int Stock;

        public Product(int id, string name, double price, int stock)
        {
            this.Id = id;
            this.Name = name;
            this.Price = price;
            this.Stock = stock;
        }

        public int GetId()
        {
            return this.Id;
        }

        public string GetName() 
        {
            return this.Name;
        }

        public double GetPrice()
        {
            return this.Price;
        }

        public int GetStock()
        {
            return this.Stock;
        }
    }
}
