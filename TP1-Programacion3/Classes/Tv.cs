using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    internal class Televisor : Producto
    {

        private double Pulgadas;
        private string TipoPantalla;

        public Televisor(string Nombre, decimal Precio, int stock, double Pulgadas, string TipoPantalla) : base(IdProducto, Codigo, Nombre, Precio, stock, TipoProducto, IdSucursal)
        {
            this.Pulgadas = Pulgadas;
            this.TipoPantalla = TipoPantalla;  
        }
        
        public override string getSpecs()
        {
            return $"Tipo de pantalla: {TipoPantalla}.\nPulgadas: {Pulgadas}.";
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
                double finalPrice = (price * quantity) + ((price * quantity) * 0.4);
                int cuotes = 12;
                double installmentPrice = finalPrice / cuotes;
                Console.WriteLine($"\nPrecio actual en ${cuotes} con interes: ${installmentPrice:F2}");
                return (cuotes, installmentPrice);
            }
            Console.WriteLine("\n Opción de pago inválida.");
            return (0, 0.0);
        }
    }
}
