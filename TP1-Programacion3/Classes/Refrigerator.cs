using MySql.Data.MySqlClient;
using System;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Classes
{
    internal class Heladera : Producto
    {
        private int CapacidadLitros;
        private string Tipo;

        public Heladera(int Codigo, string Nombre, decimal Precio, int stock, int CapacidadLitros, string Tipo, int IdSucursal)
            : base(0, Codigo, Nombre, Precio, stock, "Heladera", IdSucursal)
        {
            this.CapacidadLitros = CapacidadLitros;
            this.Tipo = Tipo;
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

                        string queryHeladera = "INSERT INTO heladera (IdProducto, CapacidadLitros, Tipo) VALUES (@IdProducto, @CapacidadLitros, @Tipo)";

                        using (MySqlCommand cmdHeladera = new MySqlCommand(queryHeladera, connection, transaction))
                        {
                            cmdHeladera.Parameters.AddWithValue("@IdProducto", this.IdProducto);
                            cmdHeladera.Parameters.AddWithValue("@CapacidadLitros", this.CapacidadLitros);
                            cmdHeladera.Parameters.AddWithValue("@Tipo", this.Tipo);

                            cmdHeladera.ExecuteNonQuery();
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
            return $"Tipo de refrigerador: {Tipo}.\nCapacidad: {CapacidadLitros} litros.";
        }

        public override (int, decimal) CalculateFinalPrice(int quantity, int option)
        {
            decimal price = GetPrice();

            if (option == 1)
            {
                decimal finalPrice = (price * quantity) - ((price * quantity) * 0.2m);
                int cuotes = 0;

                Console.WriteLine($"\nPrecio actual en efectivo: ${finalPrice}");

                return (cuotes, finalPrice);
            }
            else if (option == 2)
            {
                decimal finalPrice = price * quantity;
                int cuotes = 6;
                decimal installmentPrice = finalPrice / cuotes;

                Console.WriteLine($"\nPrecio actual en {cuotes} sin interes: ${installmentPrice:F2}");

                return (cuotes, installmentPrice);
            }
            else if (option == 3)
            {
                decimal finalPrice = (price * quantity) + ((price * quantity) * 0.2m);
                int cuotes = 12;
                decimal installmentPrice = finalPrice / cuotes;

                Console.WriteLine($"\nPrecio actual en {cuotes} con interes: ${installmentPrice}");

                return (cuotes, installmentPrice);
            }

            Console.WriteLine("\n Opción de pago inválida.");
            return (0, 0.0m);
        }
    }
}