using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeTransporte
{
    internal class Prestamo
    {
        // Atributos
        private double monto;
        private int meses;
        
        // Propiedades public con validacion > 0
        public double Monto
        {
            get { return monto; }
            set { monto = (value > 0) ? value : 1; }
        }

        public int Meses
        {
            get { return meses; }
            set { meses = (value > 0) ? value : 1; }
        }

        // Constructor
        public Prestamo(double monto, int meses)
        {
            Monto = monto;
            Meses = meses;
        }

        // Metodo virtual, esta 0 porque las hijas hacen el calculo
        public virtual double CalcularTotal()
        {
            return 0;
        }

    }
}
