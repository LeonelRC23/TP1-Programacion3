using System;
using System.Threading;
using MySql.Data.MySqlClient;
using TP1_Programacion3.Classes;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Views
{
    internal class Delete_Product
    {
        public static void DeleteProductView(int branchSelected)
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR PRODUCTO ===");
            Sucursal newSucursal = new Sucursal(branchSelected);
            newSucursal.showProducts();

            Console.WriteLine("\nIngrese el ID del producto que desea ELIMINAR (o 0 para cancelar):");
            Console.Write("R: ");

            if (!int.TryParse(Console.ReadLine(), out int productId) || productId == 0)
            {
                Console.WriteLine("Operación cancelada, volviendo al menú anterior.");
                Thread.Sleep(1500);
                return;
            }

            using (MySqlConnection connection = DB_conection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string tipoProducto = "";
                    string nombreProducto = "";

                    string queryCheck = "SELECT Nombre, TipoProducto FROM producto WHERE IdProducto = @id AND IdSucursal = @sucursal";
                    using (MySqlCommand cmdCheck = new MySqlCommand(queryCheck, connection))
                    {
                        cmdCheck.Parameters.AddWithValue("@id", productId);
                        cmdCheck.Parameters.AddWithValue("@sucursal", branchSelected);

                        using (MySqlDataReader reader = cmdCheck.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nombreProducto = reader["Nombre"].ToString();
                                tipoProducto = reader["TipoProducto"].ToString();
                            }
                            else
                            {
                                Console.WriteLine("\nEl producto no existe o no pertenece a esta sucursal.");
                                Thread.Sleep(1500);
                                return;
                            }
                        }
                    }

                    Console.WriteLine($"\nATENCIÓN: Está a punto de eliminar '{nombreProducto}' (ID: {productId}).");
                    Console.WriteLine("Esta acción no se puede deshacer.");
                    Console.Write("¿Está seguro? (S/N): ");
                    string confirmacion = Console.ReadLine().ToUpper();

                    if (confirmacion != "S")
                    {
                        Console.WriteLine("\nEliminación cancelada.");
                        Thread.Sleep(1500);
                        return;
                    }

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string queryHijo = "";
                            if (tipoProducto == "Televisor")
                                queryHijo = "DELETE FROM televisor WHERE IdProducto = @id";
                            else if (tipoProducto == "Heladera")
                                queryHijo = "DELETE FROM heladera WHERE IdProducto = @id";
                            else if (tipoProducto == "Lavarropas")
                                queryHijo = "DELETE FROM lavarropas WHERE IdProducto = @id";

                            using (MySqlCommand cmdHijo = new MySqlCommand(queryHijo, connection, transaction))
                            {
                                cmdHijo.Parameters.AddWithValue("@id", productId);
                                cmdHijo.ExecuteNonQuery();
                            }

                            string queryPadre = "DELETE FROM producto WHERE IdProducto = @id";
                            using (MySqlCommand cmdPadre = new MySqlCommand(queryPadre, connection, transaction))
                            {
                                cmdPadre.Parameters.AddWithValue("@id", productId);
                                cmdPadre.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            Console.WriteLine("\n¡Producto eliminado correctamente de la base de datos!");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            if (ex.Message.Contains("foreign key constraint"))
                            {
                                Console.WriteLine("\nERROR: No se puede eliminar este producto porque tiene ventas registradas en el historial.");
                            }
                            else
                            {
                                Console.WriteLine($"\nError al eliminar el producto: {ex.Message}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError de conexión: {ex.Message}");
                }
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}