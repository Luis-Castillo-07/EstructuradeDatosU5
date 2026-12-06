using System;

namespace ClasificacionNumeros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numeros =
                GeneradorNumeros.Generar(20);

            int[] originales =
                (int[])numeros.Clone();

            Estadisticas estadisticas =
                new Estadisticas();

            Console.WriteLine("=== DATOS ORIGINALES ===");
            GeneradorNumeros.Mostrar(originales);

            QuickSort.Ordenar(
                numeros,
                0,
                numeros.Length - 1,
                estadisticas);

            Console.WriteLine("\n=== DATOS ORDENADOS ===");
            GeneradorNumeros.Mostrar(numeros);

            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine(
                $"Comparaciones: {estadisticas.Comparaciones}");

            Console.WriteLine(
                $"Llamadas recursivas: {estadisticas.LlamadasRecursivas}");

            Console.ReadKey();
        }
    }
}git