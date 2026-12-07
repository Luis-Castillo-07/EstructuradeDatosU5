namespace Programa7RadixSort
{
    public class RadixSort
    {
        public void Ordenar(Identificacion[] datos)
        {
            int maximo = ObtenerMaximo(datos);

            /*
             * Procesamiento por dígitos:
             *
             * exp = 1     -> unidades
             * exp = 10    -> decenas
             * exp = 100   -> centenas
             * exp = 1000  -> millares
             *
             * En cada recorrido se distribuyen los números
             * según el dígito correspondiente y luego se
             * reconstruye el arreglo ordenado para ese dígito.
             */

            for (int exp = 1; maximo / exp > 0; exp *= 10)
            {
                ContarOrdenamiento(datos, exp);
            }
        }

        private int ObtenerMaximo(Identificacion[] datos)
        {
            int maximo = datos[0].Numero;

            for (int i = 1; i < datos.Length; i++)
            {
                if (datos[i].Numero > maximo)
                {
                    maximo = datos[i].Numero;
                }
            }

            return maximo;
        }

        private void ContarOrdenamiento(
            Identificacion[] datos,
            int exp)
        {
            int n = datos.Length;

            Identificacion[] salida =
                new Identificacion[n];

            int[] conteo = new int[10];

            // Contar frecuencia del dígito actual
            for (int i = 0; i < n; i++)
            {
                int indice =
                    (datos[i].Numero / exp) % 10;

                conteo[indice]++;
            }

            // Acumular posiciones
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Construir arreglo auxiliar
            for (int i = n - 1; i >= 0; i--)
            {
                int indice =
                    (datos[i].Numero / exp) % 10;

                salida[conteo[indice] - 1] = datos[i];

                conteo[indice]--;
            }

            // Copiar al arreglo original
            for (int i = 0; i < n; i++)
            {
                datos[i] = salida[i];
            }
        }
    }
}