using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Classes
{
    internal class Heladera : Producto
    {
        private int CapacidadLitros;
        private string Tipo;

        public Heladera(string Nombre, double Precio, int stock, int CapacidadLitros, string Tipo) : base(Nombre, Codigo, Precio, Stock, "Heladera")
        {
            this.CapacidadLitros = CapacidadLitros;
            this.Tipo = Tipo;
        }

        public override string getSpecs()
        {
            return $"Tipo de refrigerador: {Tipo}.\nCapacidad: {CapacidadLitros} litros.";
        }

        public override void SaveToDB(int idSucursal)
        {
            int id = SaveBaseToDB(idSucursal);

            using (MySqlConnection connection = DB_Conexion.GetConnection())
            {
                connection.Open();
                string query = @"
            INSERT INTO Heladera (IdProducto, CapacidadLitros, Tipo)
            VALUES (@idProducto, @capacidad, @tipo)";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@idProducto", id);
                    cmd.Parameters.AddWithValue("@capacidad", this.CapacidadLitros);
                    cmd.Parameters.AddWithValue("@tipo", this.Tipo);
                    cmd.ExecuteNonQuery();
                }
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
