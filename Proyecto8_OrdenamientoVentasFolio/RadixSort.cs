namespace Programa8RadixVentas
{
    public class RadixSortVentas
    {
        public void Ordenar(Venta[] ventas)
        {
            int maximo = ObtenerMaximo(ventas);

            for (int exp = 1; maximo / exp > 0; exp *= 10)
            {
                ContarOrdenamiento(ventas, exp);
            }
        }

        private int ObtenerMaximo(Venta[] ventas)
        {
            int maximo = ventas[0].Folio;

            for (int i = 1; i < ventas.Length; i++)
            {
                if (ventas[i].Folio > maximo)
                {
                    maximo = ventas[i].Folio;
                }
            }

            return maximo;
        }

        private void ContarOrdenamiento(
            Venta[] ventas,
            int exp)
        {
            int n = ventas.Length;

            Venta[] salida = new Venta[n];
            int[] conteo = new int[10];

            // Contar frecuencia de cada dígito
            for (int i = 0; i < n; i++)
            {
                int indice =
                    (ventas[i].Folio / exp) % 10;

                conteo[indice]++;
            }

            // Acumular posiciones
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            /*
             * Se mueve el objeto completo Venta,
             * no únicamente el folio.
             * De esta forma se conserva la asociación
             * entre folio, cantidad y descripción.
             */
            for (int i = n - 1; i >= 0; i--)
            {
                int indice =
                    (ventas[i].Folio / exp) % 10;

                salida[conteo[indice] - 1] = ventas[i];

                conteo[indice]--;
            }

            for (int i = 0; i < n; i++)
            {
                ventas[i] = salida[i];
            }
        }
    }
}