namespace Programa5ShellSort
{
    public class TiempoEjecucion
    {
        public double Tiempo { get; set; }

        public TiempoEjecucion(double tiempo)
        {
            Tiempo = tiempo;
        }

        public override string ToString()
        {
            return Tiempo.ToString("F2") + " ms";
        }
    }
}