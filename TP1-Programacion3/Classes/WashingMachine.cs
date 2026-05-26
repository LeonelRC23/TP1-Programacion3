using MySql.Data.MySqlClient;
using System;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Classes
{
    internal class Lavarropas : Producto
    {
        private int CargaKg;
        private string Tipo;

        public Lavarropas(int Codigo, string Nombre, decimal Precio, int stock, int CargaKg, string Tipo, int IdSucursal)
            : base(0, Codigo, Nombre, Precio, stock, "Lavarropas", IdSucursal)
        {
            this.CargaKg = CargaKg;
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

                        string queryLavarropas = "INSERT INTO lavarropas (IdProducto, CargaKg, Tipo) VALUES (@IdProducto, @CargaKg, @Tipo)";

                        using (MySqlCommand cmdLavarropas = new MySqlCommand(queryLavarropas, connection, transaction))
                        {
                            cmdLavarropas.Parameters.AddWithValue("@IdProducto", this.IdProducto);
                            cmdLavarropas.Parameters.AddWithValue("@CargaKg", this.CargaKg);
                            cmdLavarropas.Parameters.AddWithValue("@Tipo", this.Tipo);

                            cmdLavarropas.ExecuteNonQuery();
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
            return $"Tipo de carga: {Tipo}.\nCapacidad de carga: {CargaKg} kg.";
        }

        public override (int, decimal) CalculateFinalPrice(int quantity, int option)
        {
            decimal price = GetPrice();

            if (option == 1)
            {
                decimal finalPrice = (price * quantity) - ((price * quantity) * 0.2m);
                int cuotes = 0;
                Console.WriteLine($"\nPrecio actual en efectivo: ${finalPrice:F2}");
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
                Console.WriteLine($"\nPrecio actual en {cuotes} con interes: ${installmentPrice:F2}");
                return (cuotes, installmentPrice);
            }

            Console.WriteLine("\n Opción de pago inválida.");
            return (0, 0.0m);
        }
    }
}