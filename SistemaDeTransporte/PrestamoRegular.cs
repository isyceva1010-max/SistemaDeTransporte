using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeTransporte
{
    using System;
    internal class PrestamoRegular : Prestamo
    {
        public PrestamoRegular(double monto, int meses) : base(monto, meses) { }

        public override double CalcularTotal()
        {
            double extras = 0;
            if (Meses > 12) extras += 500;
            if (Monto < 5000) extras += 200;

            return Monto + (Monto * 0.05) + extras;

        }
    }
}
    
