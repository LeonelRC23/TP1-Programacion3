using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    abstract class Product
    {
        private int Id;
        private string Name; 
        private double Price;
        private int Stock;
        private static int idCounter = 0;

        public abstract string getSpecs();

        
        
        public Product(string name, double price, int stock)
        {
            idCounter++;

            this.Id = idCounter;
            this.Name = name;
            this.Price = price;
            this.Stock = stock;
        }

        public abstract (int, double) CalculateFinalPrice(int quantity, int option);
   
        //mover funcion venta a una clase aparte ya que no es responsabilidad del producto realizar la venta.
        public void Sale(int quantity, int option)
        {
            (int, double) result = CalculateFinalPrice(quantity, option);

            if(result == (0, 0.0))
            {
                Console.WriteLine("\nLa venta no se realizo.");
            } else
            {
                SetStock(quantity);
                Console.WriteLine("\nLa venta se realizo con exito.");
                Thread.Sleep(2000);
            }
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

        public void SetStock(int quantity)
        {
            this.Stock = Stock - quantity;
        }
    }
}
