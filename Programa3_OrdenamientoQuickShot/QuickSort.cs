namespace ClasificacionNumeros
{
    public class QuickSort
    {
        public static void Ordenar(
            int[] arreglo,
            int inicio,
            int fin,
            Estadisticas estadisticas)
        {
            estadisticas.LlamadasRecursivas++;

            if (inicio < fin)
            {
                int pivote = Particionar(
                    arreglo,
                    inicio,
                    fin,
                    estadisticas);

                Ordenar(
                    arreglo,
                    inicio,
                    pivote - 1,
                    estadisticas);

                Ordenar(
                    arreglo,
                    pivote + 1,
                    fin,
                    estadisticas);
            }
        }

        private static int Particionar(
            int[] arreglo,
            int inicio,
            int fin,
            Estadisticas estadisticas)
        {
            int pivote = arreglo[fin];
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                estadisticas.Comparaciones++;

                if (arreglo[j] <= pivote)
                {
                    i++;

                    int temp = arreglo[i];
                    arreglo[i] = arreglo[j];
                    arreglo[j] = temp;
                }
            }

            int auxiliar = arreglo[i + 1];
            arreglo[i + 1] = arreglo[fin];
            arreglo[fin] = auxiliar;

            return i + 1;
        }
    }
}