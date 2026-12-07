using System;

namespace Programa6ShellSort
{
    public class MostrarMatriculas
    {
        public void Mostrar(Matricula[] matriculas, string titulo)
        {
            Console.WriteLine("\n" + titulo);

            foreach (Matricula matricula in matriculas)
            {
                Console.WriteLine(matricula);
            }
        }
    }
}