using System.Collections.Generic;

namespace InventarioProductos
{
    public class BubbleSort
    {
        public static void OrdenarPorPrecio(List<Producto> productos)
        {
            int n = productos.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (productos[j].Precio > productos[j + 1].Precio)
                    {
                        Producto auxiliar = productos[j];
                        productos[j] = productos[j + 1];
                        productos[j + 1] = auxiliar;
                    }
                }
            }
        }
    }
}