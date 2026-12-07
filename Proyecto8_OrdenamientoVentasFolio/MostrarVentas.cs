using System;

namespace Programa8RadixVentas
{
    public class MostrarVentas
    {
        public void Mostrar(Venta[] ventas, string titulo)
        {
            Console.WriteLine("\n" + titulo);
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Folio\tCantidad\tDescripción");
            Console.WriteLine("------------------------------------------");

            foreach (Venta venta in ventas)
            {
                Console.WriteLine(
                    venta.Folio + "\t" +
                    venta.Cantidad.ToString("F2") + "\t\t" +
                    venta.Descripcion
                );
            }
        }
    }
}