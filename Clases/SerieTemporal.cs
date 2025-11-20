using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class SerieTemporal
    {
        private string condicionAlarma {  get; set; }
        private DateTime fechaHoraInicioRegistroMuestras { get; set; }
        private DateTime fechaHoraRegistro {  get; set; }
        private double frecuenciaMuestreo { get; set; }
        private List<MuestraSismica> muestraSismica { get; set; }
        private Estado estado { get; set; }
        private Sismografo sismografo { get; set; }

        //constructor 
        public SerieTemporal(string condicionAlarma, DateTime fechaHoraInicioRegistroMuestras, DateTime fechaHoraRegistro, double frecuenciaMuestreo, List<MuestraSismica> muestraSismica, Estado estado, Sismografo sismografo)
        {
            this.condicionAlarma = condicionAlarma;
            this.fechaHoraInicioRegistroMuestras = fechaHoraInicioRegistroMuestras;
            this.fechaHoraRegistro = fechaHoraRegistro;
            this.frecuenciaMuestreo = frecuenciaMuestreo;
            this.muestraSismica = muestraSismica;
            this.estado = estado;
            this.sismografo = sismografo;
        }
        public List<List<string>> getDatos2()
        {
            //List<string> lista = new List<string>();
            List<List<string>> listadelista = new List<List<string>>();
            string nombre, codigo, datos;
            (nombre, codigo) = sismografo.getIdentificadorSismografo();
            int cont = 0;
            for (int i = 0; i < muestraSismica.Count; i++)
            {
                List<string> lista = new List<string>();
                //datos.Add("Muestra "+cont.ToString()+);
                datos = muestraSismica[i].getDatos();
                lista.Add(codigo + nombre);
                lista.Add("Muestra: " + (cont + 1));
                lista.Add(datos);
                listadelista.Add(lista);
                cont++;
            }
            return listadelista;
        }

    }
}
