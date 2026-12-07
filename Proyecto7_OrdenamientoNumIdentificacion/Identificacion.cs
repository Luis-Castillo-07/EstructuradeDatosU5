namespace Programa7RadixSort
{
    public class Identificacion
    {
        public int Numero { get; set; }

        public Identificacion(int numero)
        {
            Numero = numero;
        }

        public override string ToString()
        {
            return Numero.ToString();
        }
    }
}