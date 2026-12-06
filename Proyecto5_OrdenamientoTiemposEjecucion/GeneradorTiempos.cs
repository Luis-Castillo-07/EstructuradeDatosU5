using System;

namespace Programa5ShellSort
{
    public class GeneradorTiempos
    {
        private Random random;

        public GeneradorTiempos()
        {
            random = new Random();
        }

        public TiempoEjecucion[] Generar(int cantidad)
        {
            TiempoEjecucion[] tiempos = new TiempoEjecucion[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                double tiempo = random.NextDouble() * 1000;
                tiempos[i] = new TiempoEjecucion(tiempo);
            }

            return tiempos;
        }
    }
}