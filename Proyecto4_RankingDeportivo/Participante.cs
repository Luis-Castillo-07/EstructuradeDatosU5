namespace RankingDeportivo
{
    public class Participante
    {
        public string Nombre { get; set; }
        public int Puntuacion { get; set; }

        public Participante(string nombre, int puntuacion)
        {
            Nombre = nombre;
            Puntuacion = puntuacion;
        }

        public override string ToString()
        {
            return $"{Nombre} - {Puntuacion} puntos";
        }
    }
}