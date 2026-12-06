using System;
using System.Collections.Generic;

namespace InventarioProductos
{
    public class Inventario
    {
        public List<Producto> Productos { get; set; }

        public Inventario()
        {
            Productos = new List<Producto>();
        }

        public void AgregarProducto(string nombre, double precio)
        {
            Productos.Add(new Producto(nombre, precio));
        }

        public void MostrarProductos()
        {
            foreach (Producto producto in Productos)
            {
                Console.WriteLine(producto);
            }
        }

        public Producto ObtenerMasBarato()
        {
            return Productos[0];
        }

        public Producto ObtenerMasCaro()
        {
            return Productos[Productos.Count - 1];
        }
    }
}