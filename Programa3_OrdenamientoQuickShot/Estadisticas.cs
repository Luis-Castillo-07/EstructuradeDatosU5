namespace ClasificacionNumeros
{
    public class Estadisticas
    {
        public int Comparaciones { get; set; }
        public int LlamadasRecursivas { get; set; }

        public Estadisticas()
        {
            Comparaciones = 0;
            LlamadasRecursivas = 0;
        }
    }
}