using System;

namespace Programa6ShellSort
{
    public class CapturaMatriculas
    {
        public Matricula[] Capturar()
        {
            const int TOTAL = 15;
            Matricula[] matriculas = new Matricula[TOTAL];

            Console.WriteLine("\nCapture 15 matrículas:");

            for (int i = 0; i < TOTAL; i++)
            {
                Console.Write($"Matrícula {i + 1}: ");
                int numero = Convert.ToInt32(Console.ReadLine());

                matriculas[i] = new Matricula(numero);
            }

            return matriculas;
        }
    }
}