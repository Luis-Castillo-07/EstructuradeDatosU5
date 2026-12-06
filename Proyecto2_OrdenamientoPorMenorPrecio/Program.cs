using System;

namespace InventarioProductos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventario inventario = new Inventario();

            Console.WriteLine("=== INVENTARIO DE PRODUCTOS ===");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"\nProducto {i}");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Precio: ");
                double precio = Convert.ToDouble(Console.ReadLine());

                inventario.AgregarProducto(nombre, precio);
            }

            Console.WriteLine("\n=== PRODUCTOS REGISTRADOS ===");
            inventario.MostrarProductos();

            BubbleSort.OrdenarPorPrecio(inventario.Productos);

            Console.WriteLine("\n=== PRODUCTOS ORDENADOS POR PRECIO ===");
            inventario.MostrarProductos();

            Console.WriteLine("\n=== PRODUCTO MÁS BARATO ===");
            Console.WriteLine(inventario.ObtenerMasBarato());

            Console.WriteLine("\n=== PRODUCTO MÁS CARO ===");
            Console.WriteLine(inventario.ObtenerMasCaro());

            Console.ReadKey();
        }
    }
}