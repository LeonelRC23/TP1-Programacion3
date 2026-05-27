using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TP1_Programacion3.Classes;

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
                        string name = Validations.ReadString("\nIngrese el nombre del producto");
                        decimal price = Validations.ReadDecimal("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        int stock = Validations.ReadInt("\nIngrese el stock disponible en la sucursal");
                        int inches = Validations.ReadInt("\nIngrese el tamaño de la pantalla (Expresado en pulgadas, ejemplo 55.5)");
                        string screenType = Validations.ReadString("\nIngrese el tipo de pantalla de la TV");

                        Televisor newTv = new Televisor(code, name, (decimal)price, stock, (int)inches, screenType, branchSelected);

                        try
                        {
                            newTv.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        }
                        catch(Exception ex)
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
                        string name = Validations.ReadString("\nIngrese el nombre del producto");
                        decimal price = Validations.ReadDecimal("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        int stock = Validations.ReadInt("\nIngrese el stock disponible en la sucursal");
                        int capacity = Validations.ReadInt("\nIngrese la capacidad de la heladera (Expresada en litros, ejemplo 350.5)");
                        string type = Validations.ReadString("\nIngrese el tipo de heladera (Ejemplo: sin freezer, con freezer, etc)");

                        Heladera newRefrigerator = new Heladera(code, name, price, stock, capacity, type, branchSelected);

                        try
                        {
                            newRefrigerator.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        } catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        Console.Clear();


                        Console.WriteLine("\nProducto agregado correctamente.");
                        Thread.Sleep(1500);

                        break;
                    }

                case 3:
                    {
                        Console.Clear();
                        Console.WriteLine("[Creando lavarropas]");
                        int code = Validations.ReadInt("\nIngrese el código del producto");
                        string name = Validations.ReadString("\nIngrese el nombre del producto");
                        decimal price = Validations.ReadDecimal("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        int stock = Validations.ReadInt("\nIngrese el stock disponible en la sucursal");
                        int loadCapacity = Validations.ReadInt("\nIngrese la capacidad de carga del lavarropas (Expresada en kg, ejemplo 7.5)");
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

                        Console.Clear();


                        Console.WriteLine("\nProducto agregado correctamente.");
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


    
    
    }
}
