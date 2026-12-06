using System;

namespace Programa6ShellSort
{
    class Program
    {
        static void Main(string[] args)
        {
            string respuesta;

            do
            {
                CapturaMatriculas capturador = new CapturaMatriculas();
                MostrarMatriculas mostrador = new MostrarMatriculas();
                ShellSort shellSort = new ShellSort();

                Matricula[] matriculas = capturador.Capturar();

                mostrador.Mostrar(
                    matriculas,
                    "Matrículas capturadas:"
                );

                shellSort.Ordenar(matriculas);

                mostrador.Mostrar(
                    matriculas,
                    "Matrículas ordenadas ascendentemente:"
                );

                Console.Write("\n¿Desea ordenar otra secuencia? (S/N): ");
                respuesta = Console.ReadLine().ToUpper();

            } while (respuesta == "S");

            Console.WriteLine("\nPrograma finalizado.");
            Console.ReadKey();
        }
    }
}