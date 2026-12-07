namespace Programa8RadixVentas
{
    public class Venta
    {
        public int Folio { get; set; }
        public double Cantidad { get; set; }
        public string Descripcion { get; set; }

        public Venta(int folio, double cantidad, string descripcion)
        {
            Folio = folio;
            Cantidad = cantidad;
            Descripcion = descripcion;
        }
    }
}