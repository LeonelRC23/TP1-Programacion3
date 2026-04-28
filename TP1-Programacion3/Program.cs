using System;
using System.Collections.Generic;
using System.Threading;
using TP1_Programacion3.Classes;

namespace TP1_Programacion3
{
    internal class Program
    {
        static List<Product> productsListCentro = new List<Product>();
        static List<Product> productsListNorte = new List<Product>();
        static void Main(string[] args)
        {
            int branchOption;
            int productsOption;

            Tv tv1 = new Tv("TV Samsung", 1000.00, 100, 35.5, "Oled");
            Tv tv2 = new Tv("TV LG", 1200.00, 120, 50.5, "Nano Oled");

            productsListCentro.Add(tv1);
            productsListNorte.Add(tv2);

            Sucursal sucursalCentro = new Sucursal("Centro", productsListCentro);
            Sucursal sucursalNorte = new Sucursal("Norte", productsListNorte);

            do
            {
                Console.WriteLine("\n=== SISTEMA DE VENTAS ===");
                Console.WriteLine("1- Sucursal centro.");
                Console.WriteLine("2- Sucursal norte.");
                Console.WriteLine("0- Salir.");
                Console.Write("Seleccione una sucursal: ");
                
                
                if (!int.TryParse(Console.ReadLine(), out branchOption))
                {
                    branchOption= -1;
                    Console.WriteLine("Entrada no valida, presione una tecla para continuar...");

                    Console.ReadKey();
                  
                    continue;
                }
                
                {
                    if(branchOption == 1 || branchOption == 2)
                    {
                        Console.Clear();
                        Console.WriteLine("\nSucursal seleccionada correctamente");
                        Thread.Sleep(1100);
                        Console.Clear();
                    }

                }
                if (branchOption == 1)
                {
                    do
                    {
                        Console.Clear();
                        Console.WriteLine("\n--- Menú de Sucursal Centro ---");
                        Console.WriteLine("1- Agregar un producto.");
                        Console.WriteLine("2- Listar productos.");
                        Console.WriteLine("3- Vender un producto.");
                        Console.WriteLine("0- Volver al menú de sucursales.");
                        Console.Write("Ingrese una opción: ");

                        if (!int.TryParse(Console.ReadLine(), out productsOption)) productsOption = -1;

                        switch (productsOption)
                        {
                            case 1:
                                AddProduct(1);
                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("\n[Listado de Productos]");
                                sucursalCentro.showProducts();
                                Console.ReadKey();
                                break;
                            case 3:
                                Console.Clear();
                                Console.WriteLine("Ingrese el id del producto a vender");
                                Console.Write("R: ");
                                int productId = int.Parse(Console.ReadLine());
                                bool productFound = false;

                                foreach (Product product in productsListCentro)
                                {
                                    if(productId == product.GetId())
                                    {
                                        productFound = true;
                                        Console.WriteLine("\nProducto encontrado!");
                                        Console.WriteLine("\nIngrese la cantidad a vender");
                                        Console.Write("R: ");
                                        int quantity = int.Parse(Console.ReadLine());
                                        Console.WriteLine("\nElija el metodo de pago");
                                        Console.WriteLine("\n1- Efectivo.");
                                        Console.WriteLine("\n2- 6 cuotas sin interes.");
                                        Console.WriteLine("\n3- 12 cuotas con interes.");
                                        Console.Write("R: ");
                                        int paymentOption = int.Parse(Console.ReadLine());
                                        product.Sale(quantity, paymentOption);
                                        Console.ReadKey(); Console.Clear();
                                        break;

                                    }
                                }

                                if (!productFound)
                                {
                                    Console.WriteLine("Producto no encontrado, volviendo al menu anterior...");
                                    Thread.Sleep(1500);
                                }
                                break;
                            case 0:
                                Console.Clear();
                                Console.WriteLine("\nVolviendo al menú principal...");
                                Thread.Sleep(1100);
                                Console.Clear();

                                break;
                            default:
                                Console.Clear();
                                Console.WriteLine("\nOpción no válida.");
                                break;
                        }

                    } while (productsOption != 0);
                }
                else if (branchOption == 2)
                {
                    do
                    {   Console.Clear();
                        Console.WriteLine("\n--- Menú de Sucursal Norte ---");
                        Console.WriteLine("1- Agregar un producto.");
                        Console.WriteLine("2- Listar productos.");
                        Console.WriteLine("3- Vender un producto.");
                        Console.WriteLine("0- Volver al menú de sucursales.");
                        Console.Write("Ingrese una opción: ");
                        if (!int.TryParse(Console.ReadLine(), out productsOption)) productsOption = -1;
                        switch (productsOption)
                        {
                            case 1:
                                AddProduct(2);
                                break;
                            case 2:
                                Console.WriteLine("\n[Listado de Productos]");
                                sucursalNorte.showProducts();
                                Console.ReadKey();
                                break;
                            case 3:
                                Console.Clear();
                                Console.WriteLine("Ingrese el id del producto a vender: ");
                                int productId = int.Parse(Console.ReadLine());
                                bool productFound = false;

                                foreach (Product product in productsListNorte)
                                {
                                    if (productId == product.GetId())
                                    {
                                        productFound = true;
                                        Console.WriteLine("\nProducto encontrado!");
                                        Console.WriteLine("\nIngrese la cantidad a vender: ");
                                        Console.Write("R: ");
                                        int quantity = int.Parse(Console.ReadLine());
                                        Console.WriteLine("\nElija el metodo de pago: ");
                                        Console.WriteLine("\n1- Efectivo.");
                                        Console.WriteLine("\n2- 6 cuotas sin interes.");
                                        Console.WriteLine("\n3- 12 cuotas con interes.");
                                        Console.Write("R: ");
                                        int paymentOption = int.Parse(Console.ReadLine());
                                        Console.Clear();
                                        product.Sale(quantity, paymentOption);                                       
                                        Console.ReadKey(); 
                                        Console.Clear(); 
                                        break;
                                    }
                                }

                                if (!productFound)
                                {
                                    Console.WriteLine("Producto no encontrado, volviendo al menu anterior...");
                                    Thread.Sleep(1500);
                                }

                                break;
                            case 0:
                                Console.WriteLine("\nVolviendo al menú principal...");
                                break;
                            default:
                                Console.WriteLine("\nOpción no válida.");
                                break;
                        }
                    } while (productsOption != 0);
                }
                else if (branchOption != 0)
                {
                    Console.Clear();
                    Console.WriteLine("\nSucursal no encontrada.");
                    Thread.Sleep(1500);
                    Console.Clear();
                }

            } while (branchOption != 0); 

            Console.WriteLine("\n¡Gracias por utilizar el sistema!");
        }

        public static void AddProduct(int branchSelected)
        {
            int option;
            Console.Clear();
            Console.WriteLine("\n[Tipo de producto a crear]");
            Console.WriteLine("\n1- TV.");
            Console.WriteLine("\n2- Heladera.");
            Console.WriteLine("\n3- Lavarropas.");
            Console.Write("Ingrese una opción: ");
            
            if(!int.TryParse(Console.ReadLine(), out option)) option = -1;

            switch (option)
            {
                case 1:
                    {
                        Console.Clear();
                        Console.WriteLine("\n[Creando TV]");
                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        Console.Write("R: ");
                        double price = double.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        int stock = int.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el tamaño de la pantalla (Expresado en pulgadas, ejemplo 55.5)");
                        Console.Write("R: ");
                        double inches = double.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el tipo de pantalla de la TV");
                        Console.Write("R: ");
                        string screenType = Console.ReadLine();

                        Tv newTv = new Tv(name, price, stock, inches, screenType);

                        if(branchSelected == 1)
                        {
                            productsListCentro.Add(newTv);
                        } else if (branchSelected == 2)
                        {
                            productsListNorte.Add(newTv);
                        }

                        Console.WriteLine("\nProducto agregado correctamente.");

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
                        double price = double.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        int stock = int.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese la capacidad de la heladera (Expresada en litros, ejemplo 350.5)");
                        Console.Write("R: ");
                        double capacity = double.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el tipo de heladera (Ejemplo: sin freezer, con freezer, etc)");
                        Console.Write("R: ");
                        string type = Console.ReadLine();

                        Refrigerator newRefrigerator = new Refrigerator(name, price, stock, capacity, type);

                        if (branchSelected == 1)
                        {
                            productsListCentro.Add(newRefrigerator);

                        }
                        else if (branchSelected == 2)
                        {
                            productsListNorte.Add(newRefrigerator);
                        }

                        Console.WriteLine("\nProducto agregado correctamente.");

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
                        double price = double.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        int stock = int.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese la capacidad de carga del lavarropas (Expresada en kg, ejemplo 7.5)");
                        Console.Write("R: ");
                        double loadCapacity = double.Parse(Console.ReadLine());
                        Console.WriteLine("\nIngrese el tipo de lavarropas (Ejemplo: carga frontal, carga superior, etc)");
                        Console.Write("R: ");
                        string type = Console.ReadLine();

                        WashingMachine newWashingMachine = new WashingMachine(name, price, stock, loadCapacity, type);

                        if (branchSelected == 1)
                        {
                            productsListCentro.Add(newWashingMachine);

                        }
                        else if (branchSelected == 2)
                        {
                            productsListNorte.Add(newWashingMachine);
                        }

                        Console.WriteLine("\nProducto agregado correctamente.");

                        break;
                    }

                default:
                    {
                        Console.Clear();
                        Console.WriteLine("\nOpción no válida.");

                        break;
                    }
            }
        }


    }
}