using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class MagnitudRichter
    {
        private string descripcionMagnitud {  get; set; }
        private double numero {  get; set; }

        public void setMagnitud(double numero)
        {  this.numero = numero; }

        public MagnitudRichter(double numero, string descripcionMagnitud )
        {
            this.numero = numero;
            this.descripcionMagnitud = descripcionMagnitud;
            
        }
        public double getValor()
        { return this.numero; }
    }
}
