using System.Collections.Generic;

namespace OrdenamientoCalificaciones
{
    public class BubbleSort
    {
        public static void Ordenar(
            List<Estudiante> estudiantes,
            bool ascendente,
            Estadisticas estadisticas)
        {
            int n = estudiantes.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    estadisticas.Comparaciones++;

                    bool intercambiar = false;

                    if (ascendente)
                    {
                        if (estudiantes[j].Calificacion >
                            estudiantes[j + 1].Calificacion)
                        {
                            intercambiar = true;
                        }
                    }
                    else
                    {
                        if (estudiantes[j].Calificacion <
                            estudiantes[j + 1].Calificacion)
                        {
                            intercambiar = true;
                        }
                    }

                    if (intercambiar)
                    {
                        Estudiante aux = estudiantes[j];
                        estudiantes[j] = estudiantes[j + 1];
                        estudiantes[j + 1] = aux;

                        estadisticas.Intercambios++;
                    }
                }
            }
        }
    }
}