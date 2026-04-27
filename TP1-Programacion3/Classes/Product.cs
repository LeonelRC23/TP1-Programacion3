using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    abstract class Product
    {
        private int Id { get; }
        private string Name { get; }
        private double Price;
        private int Stock;
        private static int idCounter = 0;

        public Product(string name, double price, int stock)
        {
            idCounter++;

            this.Id = idCounter;
            this.Name = name;
            this.Price = price;
            this.Stock = stock;


        }

        public (int, double) CalculateFinalPrice(int quantity, int option)
        {
            // Hacer este metodo abstracto y que cada clase hija lo implemente a su manera, por ejemplo, el producto de tecnologia no tiene descuento por pago en efectivo, pero el producto de ropa si tiene un descuento del 20% por pago en efectivo.
            double price = GetPrice();

            if (option == 1)
            {
                double finalPrice = (price * quantity) - ((price * quantity) * 0.2);
                int cuotes = 0;

                Console.WriteLine("\nPrecio actual en efectivo: " + finalPrice);

                return (cuotes, finalPrice);

            }
            else if (option == 2)
            {
                double finalPrice = price * quantity;
                int cuotes = 6;
                double installmentPrice = finalPrice / cuotes;

                Console.WriteLine("\nPrecio actual en " + cuotes + " sin interes: " + installmentPrice);

                return (cuotes, installmentPrice);

            }
            else if (option == 3)
            {
                double finalPrice = price * quantity;
                int cuotes = 12;
                double installmentPrice = finalPrice / cuotes;

                Console.WriteLine("\nPrecio actual en " + cuotes + " con interes: " + installmentPrice);

                return (cuotes, installmentPrice);
            }

            Console.WriteLine("\n Opción de pago inválida.");
            return (0, 0.0);
        }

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
