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

        private int Pulgadas;
        private string TipoPantalla;

        public Televisor(string Nombre, int Codigo, decimal Precio, int Stock, int Pulgadas, string TipoPantalla) : base(Nombre, Codigo, Precio, Stock, "Televisor")
        {
            this.Pulgadas = Pulgadas;
            this.TipoPantalla = TipoPantalla;  
        }
        
        public override string getSpecs()
        {
            return $"Tipo de pantalla: {TipoPantalla}.\nPulgadas: {Pulgadas}.";
        }

        public override void SaveToDB(int idSucursal)
        {
            int id = SaveBaseToDB(idSucursal);

            try
            {
                using (MySqlConnection connection = DB_Conexion.GetConnection())
                {
                    connection.Open();
                    string query = @"
            INSERT INTO Televisor (IdProducto, Pulgadas, TipoPantalla)
            VALUES (@idProducto, @pulgadas, @tipoPantalla)";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@idProducto", id);
                        cmd.Parameters.AddWithValue("@pulgadas", this.Pulgadas);
                        cmd.Parameters.AddWithValue("@tipoPantalla", this.TipoPantalla);
                        int affected = cmd.ExecuteNonQuery();
                        if (affected == 0)
                        {
                            Console.WriteLine("Warning: inserting Televisor affected 0 rows.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting Televisor into DB: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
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
