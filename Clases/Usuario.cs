using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class Usuario
    {
        private string contraseña { get; set; }
        private string nombreUsuario { get; set; }
        private Empleado empleado { get; set; }

        public Empleado getUsuario() { return this.empleado; }
        public Usuario(string contrase, string nombreUsuario, Empleado empleado)
        {
            this.empleado = empleado;
            this.nombreUsuario = nombreUsuario;
            this.contraseña = contrase;
        }
    }
}
