using System;

namespace Programa8RadixVentas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Cantidad de registros de ventas: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            GeneradorVentas generador =
                new GeneradorVentas();

            MostrarVentas mostrar =
                new MostrarVentas();

            RadixSortVentas radixSort =
                new RadixSortVentas();

            Venta[] ventas =
                generador.Generar(cantidad);

            mostrar.Mostrar(
                ventas,
                "Registros antes del ordenamiento:"
            );

            radixSort.Ordenar(ventas);

            mostrar.Mostrar(
                ventas,
                "Registros ordenados por folio:"
            );

            Console.WriteLine(
                "\nOrdenamiento completado."
            );

            Console.ReadKey();
        }
    }
}