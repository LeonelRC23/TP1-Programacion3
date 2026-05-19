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

        public override string getSpecs()
        {
            return $"Tipo de refrigerador: {type}.\nCapacidad: {capacity} litros.";
        }

        public override (int, double) CalculateFinalPrice(int quantity, int option)
        {
            double price = GetPrice();

            if (option == 1)
            {
                double finalPrice = (price * quantity) - ((price * quantity) * 0.2);
                int cuotes = 0;

                Console.WriteLine($"\nPrecio actual en efectivo: ${finalPrice}");

                return (cuotes, finalPrice);

            }
            else if (option == 2)
            {
                double finalPrice = price * quantity;
                int cuotes = 6;
                double installmentPrice = finalPrice / cuotes;

                Console.WriteLine($"\nPrecio actual en ${cuotes} sin interes: ${installmentPrice:F2}");

                return (cuotes, installmentPrice);

            }
            else if (option == 3)
            {
                double finalPrice = (price * quantity) + ((price * quantity) * 0.2);
                int cuotes = 12;
                double installmentPrice = finalPrice / cuotes;

                Console.WriteLine($"\nPrecio actual en ${cuotes} con interes: ${installmentPrice}");

                return (cuotes, installmentPrice);
            }

            Console.WriteLine("\n Opción de pago inválida.");
            return (0, 0.0);
        }
    }
}
