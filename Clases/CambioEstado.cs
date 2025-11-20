using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class CambioEstado
    {
        private DateTime fechaHoraInicio { get; set; }
        private DateTime? fechaHoraFin { get; set; }
        private Estado estado { get; set; }
        private Empleado responsableInspeccion { get; set; }
        public bool esEstadoActual()
        {
            return fechaHoraFin == null;
        }
    

        public CambioEstado (DateTime fechaHoraInicio, DateTime? fechaHoraFin, Estado estado,
            Empleado responsable)
        {
            this.fechaHoraInicio = fechaHoraInicio;
            this.fechaHoraFin = fechaHoraFin;
            this.estado = estado;
            this.responsableInspeccion = responsable;

        }
        
        public void setFechaHoraFin()
        {
            this.fechaHoraFin = DateTime.Now;
        }

        public Estado getEstado()
        {
            return this.estado;
        }
    }
}
