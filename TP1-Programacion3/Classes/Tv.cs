using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Classes
{
    internal class Televisor : Producto
    {

        private double Pulgadas;
        private string TipoPantalla;

        public Televisor(int Codigo, string Nombre, decimal Precio, int stock, int Pulgadas, string TipoPantalla, int IdSucursal) : base(0, Codigo, Nombre, Precio, stock, "Televisor", IdSucursal)
        {
            this.Pulgadas = Pulgadas;
            this.TipoPantalla = TipoPantalla;  
        }

        public void SaveInDatabase()
        {
            using (MySqlConnection connection = DB_conection.GetConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string queryProd = "INSERT INTO producto (Codigo, Nombre, Precio, Stock, TipoProducto, IdSucursal) VALUES (@Codigo, @Nombre, @Precio, @Stock, @TipoProducto, @IdSucursal)";
                        using (MySqlCommand cmdProd = new MySqlCommand(queryProd, connection, transaction))
                        {
                            cmdProd.Parameters.AddWithValue("@Codigo", this.Codigo);
                            cmdProd.Parameters.AddWithValue("@Nombre", this.Nombre);
                            cmdProd.Parameters.AddWithValue("@Precio", this.Precio);
                            cmdProd.Parameters.AddWithValue("@Stock", this.Stock);
                            cmdProd.Parameters.AddWithValue("@TipoProducto", this.TipoProducto);
                            cmdProd.Parameters.AddWithValue("@IdSucursal", this.IdSucursal);
                            cmdProd.ExecuteNonQuery();

                            this.IdProducto = Convert.ToInt32(cmdProd.LastInsertedId);
                        }

                        string queryTv = "INSERT INTO televisor (IdProducto, Pulgadas, TipoPantalla) VALUES (@IdProducto, @Pulgadas, @TipoPantalla)";
                        using (MySqlCommand cmdTv = new MySqlCommand(queryTv, connection, transaction))
                        {
                            cmdTv.Parameters.AddWithValue("@IdProducto", this.IdProducto);
                            cmdTv.Parameters.AddWithValue("@Pulgadas", this.Pulgadas);
                            cmdTv.Parameters.AddWithValue("@TipoPantalla", this.TipoPantalla);
                            cmdTv.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        
        public override string getSpecs()
        {
            return $"Tipo de pantalla: {TipoPantalla}.\nPulgadas: {Pulgadas}.";
        }
        public override (int, decimal) CalculateFinalPrice(int quantity, int option)
        {
            decimal price = GetPrice();
            if (option == 1)
            {
                decimal finalPrice = (price * quantity) - ((price * quantity) * 0.2m);
                int cuotes = 0;
                Console.WriteLine($"\nPrecio actual en efectivo: ${finalPrice}, se aplico un descuento del 20%");
                return (cuotes, finalPrice);
            }
            else if (option == 2)
            {
                decimal finalPrice = price * quantity;
                int cuotes = 6;
                decimal installmentPrice = finalPrice / cuotes;
                Console.WriteLine($"\nPrecio actual en ${cuotes} sin interes: ${installmentPrice:F2}");
                return (cuotes, installmentPrice);
            }
            else if (option == 3)
            {
                decimal finalPrice = (price * quantity) + ((price * quantity) * 0.4m);
                int cuotes = 12;
                decimal installmentPrice = finalPrice / cuotes;
                Console.WriteLine($"\nPrecio actual en ${cuotes} con interes: ${installmentPrice:F2}");
                return (cuotes, installmentPrice);
            }
            Console.WriteLine("\n Opción de pago inválida.");
            return (0, 0.0m);
        }
    }
}
