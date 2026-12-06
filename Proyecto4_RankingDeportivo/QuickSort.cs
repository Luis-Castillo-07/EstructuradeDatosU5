using System.Collections.Generic;

namespace RankingDeportivo
{
    public class QuickSort
    {
        public static void Ordenar(
            List<Participante> participantes,
            int inicio,
            int fin,
            Estadisticas estadisticas)
        {
            if (inicio < fin)
            {
                int pivote = Particionar(
                    participantes,
                    inicio,
                    fin,
                    estadisticas);

                Ordenar(
                    participantes,
                    inicio,
                    pivote - 1,
                    estadisticas);

                Ordenar(
                    participantes,
                    pivote + 1,
                    fin,
                    estadisticas);
            }
        }

        private static int Particionar(
            List<Participante> participantes,
            int inicio,
            int fin,
            Estadisticas estadisticas)
        {
            int pivote = participantes[fin].Puntuacion;
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                estadisticas.Comparaciones++;

                // Mayor a menor
                if (participantes[j].Puntuacion >= pivote)
                {
                    i++;

                    Participante auxiliar = participantes[i];
                    participantes[i] = participantes[j];
                    participantes[j] = auxiliar;

                    estadisticas.Intercambios++;
                }
            }

            Participante temp = participantes[i + 1];
            participantes[i + 1] = participantes[fin];
            participantes[fin] = temp;

            estadisticas.Intercambios++;

            return i + 1;
        }
    }
}