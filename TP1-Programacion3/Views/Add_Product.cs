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

                        Console.WriteLine("\nIngrese el codigo del producto");
                        Console.Write("R: ");
                        if (!int.TryParse(Console.ReadLine(), out int codigo))
                        {
                            Console.WriteLine("Codigo no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }

                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string Nombre = Console.ReadLine();

                        Console.WriteLine("\nIngrese el precio del producto (ejemplo: 1000.00)");
                        Console.Write("R: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
                        {
                            Console.WriteLine("Precio no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }

                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        if (!int.TryParse(Console.ReadLine(), out int stock))
                        {
                            Console.WriteLine("Stock no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }

                        Console.WriteLine("\nIngrese el tamaño de la pantalla en pulgadas");
                        Console.Write("R: ");
                        if (!int.TryParse(Console.ReadLine(), out int pulgadas))
                        {
                            Console.WriteLine("Pulgadas no validas, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }

                        Console.WriteLine("\nIngrese el tipo de pantalla de la TV");
                        Console.Write("R: ");
                        string tipoPantalla = Console.ReadLine();

                        try
                        {
                            Televisor newTv = new Televisor(Nombre, codigo, precio, stock, pulgadas, tipoPantalla);
                            newTv.SaveToDB(branchSelected);
                            Console.WriteLine("\nProducto agregado correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError: {ex.Message}");
                            Console.WriteLine($"Inner: {ex.InnerException?.Message}");
                            Console.ReadKey(); // ← pause so you can read it
                        }

                        Thread.Sleep(1500);
                        break;
                    }

                case 2:
                    {
                        Console.Clear();
                        Console.WriteLine("\n[Creando Heladera]");
                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        Console.Write("R: ");
                        string inputPrice = Console.ReadLine();
                        bool priceIsString = double.TryParse(inputPrice, out double price);
                        if (!priceIsString)
                        {
                            Console.WriteLine("Precio no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        string inputStock = Console.ReadLine();
                        bool stockIsString = int.TryParse(inputStock, out int stock);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Opcion no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese la capacidad de la heladera (Expresada en litros, ejemplo 350)");
                        Console.Write("R: ");
                        string inputCapacity = Console.ReadLine();
                        bool capacityIsString = int.TryParse(inputCapacity, out int capacity);
                        if (!capacityIsString)
                        {
                            Console.WriteLine("Capacidad no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        //agregar opciones de tipo de heladera.
                        Console.WriteLine("\nIngrese el tipo de heladera (Ejemplo: sin freezer, con freezer, etc)");
                        Console.Write("R: ");
                        string type = Console.ReadLine();

                        Heladera newRefrigerator = new Heladera(name, price, stock, capacity, type);

                        if (branchSelected == 1)
                        {
                            Program.productsListCentro.Add(newRefrigerator);

                        }
                        else if (branchSelected == 2)
                        {
                            Program.productsListNorte.Add(newRefrigerator);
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
                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        Console.Write("R: ");
                        string inputPrice = Console.ReadLine();
                        bool priceIsString = double.TryParse(inputPrice, out double price);
                        if (!priceIsString)
                        {
                            Console.WriteLine("Precio no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        string inputStock = Console.ReadLine();
                        bool stockIsString = int.TryParse(inputStock, out int stock);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Opcion no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese la capacidad de carga del lavarropas (Expresada en kg, ejemplo 7)");
                        Console.Write("R: ");
                        string inputCapacity = Console.ReadLine();
                        bool capacityIsString = int.TryParse(inputCapacity, out int loadCapacity);
                        if (!capacityIsString)
                        {
                            Console.WriteLine("Opcion no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        //agergar opciones de tipo de heladera.
                        Console.WriteLine("\nIngrese el tipo de lavarropas (Ejemplo: carga frontal, carga superior, etc)");
                        Console.Write("R: ");
                        string type = Console.ReadLine();

                        Lavarropas newWashingMachine = new Lavarropas(name, price, stock, loadCapacity, type);

                        if (branchSelected == 1)
                        {
                            Program.productsListCentro.Add(newWashingMachine);

                        }
                        else if (branchSelected == 2)
                        {
                            Program.productsListNorte.Add(newWashingMachine);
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
