using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class EstacionSismologica
    {
        private string codigoEstacion {  get; set; }
        private string documentoCertificacionAdq {  get; set; }
        private DateTime fechaSolicitudCertificacion { get; set; }
        private double latitud {  get; set; }
        private double longitud { get; set;}
        private string nombre { get; set; }
        private int nroCertificacionAdquicision { get; set; }

        public EstacionSismologica(string codigoEstacion,string documentoCertificacionAdq,DateTime fechaSolicitudCertificacion,double latitud,double longitud, string nombre,
        int nroCertificacionAdquicision)
        {
            this.codigoEstacion = codigoEstacion;
            this.documentoCertificacionAdq = documentoCertificacionAdq;
            this.fechaSolicitudCertificacion = fechaSolicitudCertificacion;
            this.latitud = latitud;
            this.longitud = longitud;
            this.nombre = nombre;
            this.nroCertificacionAdquicision = nroCertificacionAdquicision;
        }

        public string getCodigoEstacion()
        { return codigoEstacion; }
        public string getNombre()
        { return nombre; }
    }
}
