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
        protected int IdProducto;
        protected int Codigo;
        protected string Nombre;
        protected decimal Precio;
        protected int Stock;
        protected string TipoProducto;
        protected int IdSucursal;
                  
        public Producto(int IdProducto, int Codigo, string Nombre, decimal Precio, int Stock, string TipoProducto, int IdSucursal)
        {
            this.IdProducto = IdProducto;
            this.Codigo = Codigo;
            this.Nombre = Nombre;
            this.Precio = Precio;
            this.Stock = Stock;
            this.TipoProducto = TipoProducto;
            this.IdSucursal = IdSucursal;
        }

        public abstract string getSpecs();
        public abstract (int, decimal) CalculateFinalPrice(int quantity, int option);

        public int GetId() { 
            return IdProducto;
        }     

        public string GetName() 
        {
            return this.Nombre;
        }

        public decimal GetPrice()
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
        public void SetId(int idDesdeBD)
        {
            this.IdProducto = idDesdeBD;
        }
    }
}
