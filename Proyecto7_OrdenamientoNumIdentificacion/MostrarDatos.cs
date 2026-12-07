using System;

namespace Programa7RadixSort
{
    public class MostrarDatos
    {
        public void Mostrar(Identificacion[] datos, string titulo)
        {
            Console.WriteLine("\n" + titulo);

            foreach (Identificacion dato in datos)
            {
                Console.Write(dato.Numero + " ");
            }

            Console.WriteLine();
        }
    }
}