using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    internal class Sucursal
    {
        private string name;
        private List<Product> productsList { get; set; } = new List<Product>();

        public Sucursal(string name, List<Product> productsList) 
        {
            this.name = name;
            this.productsList = productsList;
        }

        //la funcion no te dice que tipo de producto esta mostrando.
        public void showProducts()
        {
            foreach (Product product in productsList)
            {
                
                Console.WriteLine($"Codigo: {product.GetId()}.");
                Console.WriteLine($"Nombre: {product.GetName()}.");
                Console.WriteLine($"Precio: {product.GetPrice()}.");
                Console.WriteLine($"Stock: {product.GetStock()}.");

                if (product is Tv tv)
                {
                    Console.WriteLine($"{tv.GetTvSpecs()}");
                }

                Console.WriteLine("------------------------------");
            }
        }
    }
}
