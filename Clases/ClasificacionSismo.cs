using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class ClasificacionSismo
    {
        private double kmProfundidadDesde {  get; set; }
        private double kmProfundidadHasta { get; set; }
        private string nombre {  get; set; }

        public string getNombre()
        { return this.nombre; }

        public ClasificacionSismo(double kmProfundidadDesde, double kmProfundidadHasta, string nombre)
        {
            this.kmProfundidadDesde = kmProfundidadDesde;
            this.kmProfundidadHasta = kmProfundidadHasta;
            this.nombre = nombre;
        }
    }
}
