using System;

namespace Programa5ShellSort
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Cantidad de tiempos a generar: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            GeneradorTiempos generador = new GeneradorTiempos();
            MostrarDatos mostrar = new MostrarDatos();
            ShellSort shellSort = new ShellSort();

            TiempoEjecucion[] tiempos = generador.Generar(cantidad);

            mostrar.Mostrar(tiempos, "Lista original:");

            shellSort.Ordenar(tiempos);

            mostrar.Mostrar(tiempos, "Lista ordenada:");

            Console.WriteLine("\nEstadísticas");
            Console.WriteLine("Comparaciones: " + shellSort.Comparaciones);
            Console.WriteLine("Movimientos: " + shellSort.Movimientos);

            Console.ReadKey();
        }
    }
}