using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class MuestraSismica
    {
        private DateTime fechaHoraMuestra {  get; set; }
        private List <DetalleMuestraSismica> detalleMuestraSismica { get; set; }

        // Constructor
        public MuestraSismica(DateTime fechaHoraMuestra, List<DetalleMuestraSismica> detalleMuestraSismica)
        {
            this.fechaHoraMuestra = fechaHoraMuestra;
            this.detalleMuestraSismica = detalleMuestraSismica;
        }
        public string getDatos()
        {
            string texto = "";
            //List<string> detalle = new List<string>();
            for (int i = 0; i < detalleMuestraSismica.Count; i++)
            {
                string deno, valor;
                
                (deno, valor) = detalleMuestraSismica[i].getDatos();
                texto += deno + ": " + valor + " - " ;
                
                //detalle.Add(deno+ ":");
                //detalle.Add(valor + "-");
            }
            return texto + "Fecha y Hora: " + fechaHoraMuestra;
        }
    }
}
