using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TP1_Programacion3.Classes;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Views
{
    public static class Add_Product
    {
        public static void AddProductView(int branchSelected)
        {
            int option;
            Console.Clear();
            Console.WriteLine("\n[Tipo de producto a crear]");
            Console.WriteLine("\n1- TV.");
            Console.WriteLine("\n2- Heladera.");
            Console.WriteLine("\n3- Lavarropas.");
            Console.Write("Ingrese una opción: ");

            if (!int.TryParse(Console.ReadLine(), out option)) option = -1;

            switch (option)
            {
                case 1:
                    {
                        Console.Clear();
                        Console.WriteLine("\n[Creando TV]");
                        int code = Validations.ReadInt("\nIngrese el código del producto");

                        if (ProductCodeExists(code))
                        {
                            Console.WriteLine("\n[Error] Ya existe un producto registrado con ese código.");
                            Console.WriteLine("Volviendo al menú anterior...");
                            Thread.Sleep(2000);
                            return;
                        }

                        string name = Validations.ReadString("\nIngrese el nombre del producto");
                        decimal price = Validations.ReadDecimal("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        int stock = Validations.ReadInt("\nIngrese el stock disponible en la sucursal");
                        int inches = Validations.ReadInt("\nIngrese el tamaño de la pantalla (Expresado en pulgadas, ejemplo 55)");
                        string screenType = Validations.ReadString("\nIngrese el tipo de pantalla de la TV");

                        Televisor newTv = new Televisor(code, name, price, stock, inches, screenType, branchSelected);

                        try
                        {
                            newTv.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        Thread.Sleep(1500);
                        break;
                    }

                case 2:
                    {
                        Console.Clear();
                        Console.WriteLine("\n[Creando Heladera]");
                        int code = Validations.ReadInt("\nIngrese el código del producto");

                        if (ProductCodeExists(code))
                        {
                            Console.WriteLine("\n[Error] Ya existe un producto registrado con ese código.");
                            Console.WriteLine("Volviendo al menú anterior...");
                            Thread.Sleep(2000);
                            return;
                        }

                        string name = Validations.ReadString("\nIngrese el nombre del producto");
                        decimal price = Validations.ReadDecimal("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        int stock = Validations.ReadInt("\nIngrese el stock disponible en la sucursal");
                        int capacity = Validations.ReadInt("\nIngrese la capacidad de la heladera (Expresada en litros, ejemplo 350)");
                        string type = Validations.ReadString("\nIngrese el tipo de heladera (Ejemplo: sin freezer, con freezer, etc)");

                        Heladera newRefrigerator = new Heladera(code, name, price, stock, capacity, type, branchSelected);

                        try
                        {
                            newRefrigerator.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        Thread.Sleep(1500);
                        break;
                    }

                case 3:
                    {
                        Console.Clear();
                        Console.WriteLine("[Creando lavarropas]");
                        int code = Validations.ReadInt("\nIngrese el código del producto");

                        if (ProductCodeExists(code))
                        {
                            Console.WriteLine("\n[Error] Ya existe un producto registrado con ese código.");
                            Console.WriteLine("Volviendo al menú anterior...");
                            Thread.Sleep(2000);
                            return;
                        }

                        string name = Validations.ReadString("\nIngrese el nombre del producto");
                        decimal price = Validations.ReadDecimal("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        int stock = Validations.ReadInt("\nIngrese el stock disponible en la sucursal");
                        int loadCapacity = Validations.ReadInt("\nIngrese la capacidad de carga del lavarropas (Expresada en kg, ejemplo 7)");
                        string type = Validations.ReadString("\nIngrese el tipo de lavarropas (Ejemplo: carga frontal, carga superior, etc)");

                        Lavarropas newWashingMachine = new Lavarropas(code, name, price, stock, loadCapacity, type, branchSelected);

                        try
                        {
                            newWashingMachine.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        Thread.Sleep(1500);
                        break;
                    }

                default:
                    {
                        Console.Clear();
                        Console.WriteLine("\nOpción no válida.");
                        Thread.Sleep(1500);
                        break;
                    }
            }
        }

        private static bool ProductCodeExists(int code)
        {
            try
            {
                using (MySqlConnection connection = DB_conection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM producto WHERE codigo = @Codigo";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", code);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error crítico] Falla al consultar la base de datos: {ex.Message}");
                return true;
            }
        }
    }
}