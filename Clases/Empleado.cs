using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class Empleado
    {
        private string apellido { get; set; }
        private string mail { get; set; }
        private string nombre { get; set; }
        private uint telefono { get; set; }
        
        public Empleado (string apellido, string mail, string nombre, uint  telefono)
        {
            this.apellido = apellido;
            this.mail = mail;
            this.nombre = nombre;
            this.telefono = telefono;
        }
    }
}
