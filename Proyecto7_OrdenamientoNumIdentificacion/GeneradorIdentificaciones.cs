using System;

namespace Programa7RadixSort
{
    public class GeneradorIdentificaciones
    {
        private Random random;

        public GeneradorIdentificaciones()
        {
            random = new Random();
        }

        public Identificacion[] Generar(int cantidad)
        {
            Identificacion[] datos = new Identificacion[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                datos[i] = new Identificacion(random.Next(0, 10000));
            }

            return datos;
        }
    }
}