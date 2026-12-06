using System;

namespace Programa5ShellSort
{
    public class MostrarDatos
    {
        public void Mostrar(TiempoEjecucion[] datos, string titulo)
        {
            Console.WriteLine("\n" + titulo);

            foreach (TiempoEjecucion tiempo in datos)
            {
                Console.WriteLine(tiempo);
            }
        }
    }
}