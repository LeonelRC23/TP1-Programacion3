using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TP1_Programacion3.Classes
{
    abstract class Producto 
    {
        private int IdProducto;
        private int Codigo;
        private string Nombre; 
        private decimal Precio;
        private int Stock;
        private string TipoProducto;
        private string IdSucursal;
            
        public abstract string getSpecs();

        
        
        public Producto(int IdProducto, int Codigo, string Nombre, decimal Precio, int Stock, string TipoProducto, string IdSucursal)
        {
            this.IdProducto = IdProducto;
            this.Codigo = Codigo;
            this.Nombre = Nombre;
            this.Precio = Precio;
            this.Stock = Stock;
            this.TipoProducto = TipoProducto;
            this.IdSucursal = IdSucursal;
        }

        public abstract (int, double) CalculateFinalPrice(int quantity, int option);

        //mover funcion venta a una clase aparte ya que no es responsabilidad del producto realizar la venta.


        public int GetId() { 
            return IdProducto;
        }    
       

        public abstract (int, double) CalculateFinalPrice(int quantity, int option);
   
        
        

        public string GetName() 
        {
            return this.Nombre;
        }

        public double GetPrice()
        {
            return this.Precio;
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
