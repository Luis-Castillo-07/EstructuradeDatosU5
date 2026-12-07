using System;

namespace Programa8RadixVentas
{
    public class GeneradorVentas
    {
        private Random random;

        public GeneradorVentas()
        {
            random = new Random();
        }

        public Venta[] Generar(int cantidad)
        {
            Venta[] ventas = new Venta[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                int folio = random.Next(1000, 9999);

                double monto =
                    Math.Round(random.NextDouble() * 5000, 2);

                string descripcion =
                    "Producto " + (i + 1);

                ventas[i] =
                    new Venta(folio, monto, descripcion);
            }

            return ventas;
        }
    }
}