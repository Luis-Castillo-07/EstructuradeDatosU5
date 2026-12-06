namespace Programa6ShellSort
{
    public class Matricula
    {
        public int Numero { get; set; }

        public Matricula(int numero)
        {
            Numero = numero;
        }

        public override string ToString()
        {
            return Numero.ToString();
        }
    }
}