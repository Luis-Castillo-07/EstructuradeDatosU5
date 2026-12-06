namespace Programa6ShellSort
{
    public class ShellSort
    {
        public void Ordenar(Matricula[] matriculas)
        {
            int n = matriculas.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    Matricula temp = matriculas[i];
                    int j = i;

                    while (j >= gap &&
                           matriculas[j - gap].Numero > temp.Numero)
                    {
                        matriculas[j] = matriculas[j - gap];
                        j -= gap;
                    }

                    matriculas[j] = temp;
                }
            }
        }
    }
}