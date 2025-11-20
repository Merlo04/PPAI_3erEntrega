using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class OrigenDeGeneracion
       
    {
        private string descripcion { get; set; }
        private string nombre { get; set; }
        public string getNombre()
        { return this.nombre; }
        public OrigenDeGeneracion(string nombre, string descripcion )
        {
            this.nombre = nombre;
            this.descripcion = descripcion;
        }

        public void setNombre(string nombre)
        { this.nombre = nombre;}
    }
    
}
