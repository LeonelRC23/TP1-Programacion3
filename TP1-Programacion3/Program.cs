using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP1_Programacion3.Classes;

namespace TP1_Programacion3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int branchOption; 
            int productsOption; 

            Tv tv1 = new Tv(1, "TV Samsung", 1000.00, 100, 35.5, "Oled");

            List<Product> productsList = new List<Product>();
            productsList.Add(tv1);

            Sucursal sucursalCentro = new Sucursal("Centro", productsList);

            Console.WriteLine("Lista de sucursales:");
            Console.WriteLine("1- Sucursal centro.");
            Console.WriteLine("2- .");
            Console.Write("Seleccione una sucursal (0 para salir): ");
            branchOption = int.Parse(Console.ReadLine());

            if (branchOption == 1)
            {
                // === MENÚ SECUNDARIO (ACCIONES DE PRODUCTOS) ===
                do
                {
                    Console.WriteLine("\n--- Menú de Sucursal Centro ---");
                    Console.WriteLine("1- Agregar un producto.");
                    Console.WriteLine("2- Listar productos.");
                    Console.WriteLine("3- Vender un producto.");
                    Console.WriteLine("0- Volver al menú de sucursales."); // Opción vital para no quedar atrapado
                    Console.Write("Ingrese una opción: ");
                    productsOption = int.Parse(Console.ReadLine());

                    switch (productsOption)
                    {
                        case 1:
                            Console.WriteLine("\n[En desarrollo: Lógica para agregar producto]");
                            break;
                        case 2:
                            Console.WriteLine("\n[Listado de Productos]");
                            sucursalCentro.showProducts();
                            break;
                        case 3:
                            Console.WriteLine("\n[En desarrollo: Lógica para vender producto]");
                            break;
                        case 0:
                            Console.WriteLine("\nVolviendo al menú principal...");
                            break;
                        default:
                            Console.WriteLine("\nOpción no válida. Intente nuevamente.");
                            break;
                    }

                } while (productsOption != 0); // Este ciclo se repite hasta que el usuario pulse 0
            }
            else if (branchOption != 0 && branchOption != 1)
            {
                Console.WriteLine("\nSucursal no encontrada o en desarrollo.");
            }

        } while (branchOption != 0); // El programa completo se repite hasta pulsar 0 aquí

            Console.WriteLine("\n¡Gracias por utilizar el sistema!");
        }
}
    }
}
