using System;
using System.Collections.Generic;

namespace RankingDeportivo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Participante> participantes = new List<Participante>();
            Estadisticas estadisticas = new Estadisticas();

            Console.WriteLine("=== RANKING DEPORTIVO ===");

            Console.Write("Ingrese la cantidad de participantes: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nParticipante {i + 1}");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Puntuación: ");
                int puntuacion = Convert.ToInt32(Console.ReadLine());

                participantes.Add(
                    new Participante(nombre, puntuacion)
                );
            }

            Console.WriteLine("\n=== PARTICIPANTES REGISTRADOS ===");
            foreach (Participante participante in participantes)
            {
                Console.WriteLine(participante);
            }

            QuickSort.Ordenar(
                participantes,
                0,
                participantes.Count - 1,
                estadisticas
            );

            Console.WriteLine("\n=== RANKING FINAL ===");

            for (int i = 0; i < participantes.Count; i++)
            {
                Console.WriteLine(
                    $"Posición {i + 1}: " +
                    $"{participantes[i].Nombre} - " +
                    $"{participantes[i].Puntuacion} puntos"
                );
            }

            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine($"Comparaciones: {estadisticas.Comparaciones}");
            Console.WriteLine($"Intercambios: {estadisticas.Intercambios}");

            Console.ReadKey();
        }
    }
}