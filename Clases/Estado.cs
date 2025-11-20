using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class Estado
    {
        private string ambito {  get; set; }
        private string nombreEstado { get; set; }

        public Estado(string ambito, string nombre)
        {
            this.ambito = ambito;
            this.nombreEstado = nombre;
        }
        public bool esAmbitoEventoSismico() 
        {
            return ambito == "Evento Sismico";
        }

        public bool esAutoDetectado() 
        {
            return nombreEstado == "Auto detectado";
        }
        public bool esBloqueado()
        {
            return nombreEstado == "Bloqueado";
        }
        public bool esRechazado()
        {
            return nombreEstado == "Rechazado";
        }
        public bool esPendienteDeRevision() 
        {
            return nombreEstado == "Pendiente de revision";
        }
        public string getNombre()
        {
            return nombreEstado;
        }

    }
}
