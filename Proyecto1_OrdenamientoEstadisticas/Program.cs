using System;
using System.Collections.Generic;

namespace OrdenamientoCalificaciones
{
    internal class Program
    {
        static void Main()
        {
            List<Estudiante> estudiantes = new List<Estudiante>();

            Console.Write("Cantidad de estudiantes: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nEstudiante {i + 1}");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Calificación: ");
                double calificacion =
                    Convert.ToDouble(Console.ReadLine());

                estudiantes.Add(
                    new Estudiante(nombre, calificacion));
            }

            List<Estudiante> original =
                new List<Estudiante>();

            foreach (Estudiante e in estudiantes)
            {
                original.Add(
                    new Estudiante(e.Nombre, e.Calificacion));
            }

            Console.WriteLine("\nTipo de ordenamiento");
            Console.WriteLine("1. Menor a Mayor");
            Console.WriteLine("2. Mayor a Menor");
            Console.Write("Opción: ");

            int opcion = Convert.ToInt32(Console.ReadLine());

            bool ascendente = opcion == 1;

            Estadisticas estadisticas =
                new Estadisticas();

            BubbleSort.Ordenar(
                estudiantes,
                ascendente,
                estadisticas);

            Console.WriteLine("\n=== LISTA ORIGINAL ===");

            foreach (Estudiante e in original)
            {
                Console.WriteLine(e);
            }

            Console.WriteLine("\n=== LISTA ORDENADA ===");

            foreach (Estudiante e in estudiantes)
            {
                Console.WriteLine(e);
            }

            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine(
                $"Comparaciones: {estadisticas.Comparaciones}");

            Console.WriteLine(
                $"Intercambios: {estadisticas.Intercambios}");

            Console.ReadKey();
        }
    }
}