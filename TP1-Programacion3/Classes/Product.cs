using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TP1_Programacion3.Conections;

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

        public abstract string getSpecs();

        
        
        public Producto(string Nombre, int Codigo, decimal Precio, int Stock, string TipoProducto)
        {
            this.IdProducto = 0;
            this.Codigo = Codigo;
            this.Nombre = Nombre;
            this.Precio = Precio;
            this.Stock = Stock;
            this.TipoProducto = TipoProducto;
        }

       


        public int GetId() { 
            return IdProducto;
        }    
       

        public abstract (int, double) CalculateFinalPrice(int quantity, int option);
       
        protected int SaveBaseToDB(int idSucursal)
        {
            Console.WriteLine($"[DEBUG] Trying to insert: Codigo={this.Codigo}, Nombre={this.Nombre}, Precio={this.Precio}, Stock={this.Stock}, Tipo={this.TipoProducto}, Sucursal={idSucursal}");
            int newId = 0;
            try
            {
                using (MySqlConnection connection = DB_Conexion.GetConnection())
                {
                    connection.Open();
                    string query = @"
            INSERT INTO Producto (Codigo, Nombre, Precio, Stock, TipoProducto, IdSucursal)
            VALUES (@codigo, @nombre, @precio, @stock, @tipoProducto, @idSucursal);
            SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@codigo", this.Codigo);
                        cmd.Parameters.AddWithValue("@nombre", this.Nombre);
                        cmd.Parameters.AddWithValue("@precio", this.Precio);
                        cmd.Parameters.AddWithValue("@stock", this.Stock);
                        cmd.Parameters.AddWithValue("@tipoProducto", this.TipoProducto);
                        cmd.Parameters.AddWithValue("@idSucursal", idSucursal);

                        // Execute INSERT
                        int affected = cmd.ExecuteNonQuery();
                        if (affected == 0)
                        {
                            Console.WriteLine("Warning: inserting Producto affected 0 rows.");
                        }
                    }

                    // Retrieve last insert id in a separate query to avoid multi-statement issues
                    using (MySqlCommand idCmd = new MySqlCommand("SELECT LAST_INSERT_ID();", connection))
                    {
                        object idResult = idCmd.ExecuteScalar();
                        if (idResult != null && int.TryParse(idResult.ToString(), out int id))
                        {
                            newId = id;
                            this.IdProducto = newId;
                        }
                        else
                        {
                            Console.WriteLine("Warning: could not retrieve LAST_INSERT_ID() after inserting Producto.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting Producto into DB: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            return newId;
        }

        
        public abstract void SaveToDB(int idSucursal);



        public string GetName() 
        {
            return this.Nombre;
        }

        public decimal GetPrice() { return Precio; }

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
