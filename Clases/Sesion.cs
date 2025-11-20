using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class Sesion
    {
        private string nombre { get; set; }
        private DateTime fechaHoraInicio { get; set; }
        private DateTime? fechaHoraFin { get; set; }
        private Usuario usuario { get; set; }

        // Constructor que inicializa las propiedades
        public Sesion(string nombre, DateTime fechaHoraInicio, DateTime? fechaHoraFin, Usuario usuario)
        {
            this.nombre = nombre;
            this.fechaHoraInicio = fechaHoraInicio;
            this.fechaHoraFin = fechaHoraFin;
            this.usuario = usuario;
        }
        public bool esActivo()
        {
            return fechaHoraFin == null;
        }
        public Empleado getUsuario()
        {
            return usuario.getUsuario();
        }


    }
}
