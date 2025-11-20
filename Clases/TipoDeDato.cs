using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class TipoDeDato
    {
        private string denominacion {  get; set; }
        private string nombreUnidadMedida { get; set; }
        private string valorUmbral {  get; set; }

        // Constructor
        public TipoDeDato(string denominacion, string nombreUnidadMedida, string valorUmbral)
        {
            this.denominacion = denominacion;
            this.nombreUnidadMedida = nombreUnidadMedida;
            this.valorUmbral = valorUmbral;
        }

        public bool esTuDenominacion(string denominacion)

        {
            return denominacion == this.denominacion;
        }
        public string getDenominacion()
        {
            return denominacion;
        }
        public string getValorUmbral()
        {
            return valorUmbral;
        }
    }
}
