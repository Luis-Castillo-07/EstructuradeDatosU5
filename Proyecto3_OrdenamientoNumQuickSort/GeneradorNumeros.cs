using System;

namespace ClasificacionNumeros
{
    public class GeneradorNumeros
    {
        public static int[] Generar(int cantidad)
        {
            Random random = new Random();
            int[] numeros = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                numeros[i] = random.Next(1, 101);
            }

            return numeros;
        }

        public static void Mostrar(int[] numeros)
        {
            foreach (int numero in numeros)
            {
                Console.Write(numero + " ");
            }

            Console.WriteLine();
        }
    }
}