using System;

namespace Programa7RadixSort
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Cantidad de números a generar: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            GeneradorIdentificaciones generador =
                new GeneradorIdentificaciones();

            MostrarDatos mostrar =
                new MostrarDatos();

            RadixSort radixSort =
                new RadixSort();

            Identificacion[] identificaciones =
                generador.Generar(cantidad);

            mostrar.Mostrar(
                identificaciones,
                "Números antes del ordenamiento:"
            );

            radixSort.Ordenar(identificaciones);

            mostrar.Mostrar(
                identificaciones,
                "Números después del ordenamiento:"
            );

            Console.WriteLine(
                "\nOrdenamiento completado con Radix Sort."
            );

            Console.ReadKey();
        }
    }
}