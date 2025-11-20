using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class Sismografo
    {
        private DateTime fechaAdquisicion;
        private string identificadorSismografo;
        private string nroSerie;
        private EstacionSismologica estacionSismologica;

        public Sismografo(DateTime fechaAdquisicion, string identificadorSismografo, string nroSerie, EstacionSismologica estacionSismologica)
        {
            this.fechaAdquisicion = fechaAdquisicion;
            this.identificadorSismografo = identificadorSismografo;
            this.nroSerie = nroSerie;
            this.estacionSismologica = estacionSismologica;
        }

        public (string codigo, string nombre) getIdentificadorSismografo()
        {
            string codigo = estacionSismologica.getCodigoEstacion();
            string nombre = estacionSismologica.getNombre();
            return (codigo, nombre);
        }
    }
}
