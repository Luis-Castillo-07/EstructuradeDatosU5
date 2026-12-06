namespace Programa5ShellSort
{
    public class ShellSort
    {
        public int Comparaciones { get; private set; }
        public int Movimientos { get; private set; }

        public void Ordenar(TiempoEjecucion[] datos)
        {
            Comparaciones = 0;
            Movimientos = 0;

            int n = datos.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    TiempoEjecucion temp = datos[i];
                    Movimientos++;

                    int j = i;

                    while (j >= gap)
                    {
                        Comparaciones++;

                        if (datos[j - gap].Tiempo > temp.Tiempo)
                        {
                            datos[j] = datos[j - gap];
                            Movimientos++;
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    datos[j] = temp;
                    Movimientos++;
                }
            }
        }
    }
}