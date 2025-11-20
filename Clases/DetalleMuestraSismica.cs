using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class DetalleMuestraSismica

    {
        private string valor {  get; set; }
        private TipoDeDato tipoDeDato { get; set; }

        // Constructor
        public DetalleMuestraSismica(string valor, TipoDeDato tipoDeDato)
        {
            this.valor = valor;
            this.tipoDeDato = tipoDeDato;
        }
        public (string deno, string umbral) getDatos()
        {
            string deno = tipoDeDato.getDenominacion();
            //string umbral = tipoDeDato.getValorUmbral();
            return (deno, valor);
        }

    }
}
