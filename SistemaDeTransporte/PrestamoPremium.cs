using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SistemaDeTransporte
{
    internal class PrestamoPremium : Prestamo
    {
        // base() para mandar valores al constructor de la clase padre
        public PrestamoPremium(double monto, int meses) : base(monto, meses) { }

        public override double CalcularTotal()
        {
            double extras = 0;
            // Montos adicionales 
            if (Meses > 12) extras += 500;
            if (Monto < 5000) extras += 200;

            // Formula: Monto + (Monto * 0.02) + extras
            return Monto + (Monto * 0.02) + extras;
        }
    }
}
