using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class EventoSismico 
    {
        private DateTime fechaHoraFin {  get; set; }
        private DateTime fechaHoraOcurrencia { get; set; }
        private double latitudEpicentro { get; set; }
        private double latitudHipocentro { get; set; }
        private double longitudEpicentro { get; set; }
        private double longitudHipocentro { get; set; }
        private double valorMagnitud {  get; set; }
        private MagnitudRichter magnitud { get; set; }
        private ClasificacionSismo clasificacion { get; set; }
        private OrigenDeGeneracion origenGeneracion { get; set; }
        private AlcanceSismo alcanceSismo { get; set; }
        private List<SerieTemporal> serieTemporal { get; set; }
        private List<CambioEstado> cambiosEstado = new List<CambioEstado>();
        private Estado estadoActual { get; set; }

        private Empleado analistaSupervisor { get; set; }

        public DateTime getFechaHoraOcurrencia()
        { return this.fechaHoraOcurrencia; }

        public double getLatitudEpicentro()
        { return this.latitudEpicentro; }
        public double getLatitudHipocentro()
        { return this.latitudHipocentro; }
        public double getLongitudEpicentro()
        { return this.longitudEpicentro; }
        public double getLongitudHipocentro()
        { return this.longitudHipocentro; }
        public double getValorMagnitud()
        { return this.valorMagnitud;}
        
        public MagnitudRichter getMagnitud()
        { return this.magnitud; }
        public ClasificacionSismo getClasificacion()
        { return this.clasificacion; }
        public OrigenDeGeneracion getOrigen()
        { return this.origenGeneracion; }
        public AlcanceSismo getAlcance()
        { return this.alcanceSismo; }
        public List<CambioEstado> getCambiosEstado()
        { return this.cambiosEstado; }
        public Empleado getAnalistaSupervisor()
        { return this.analistaSupervisor; }
        public List<SerieTemporal> getSerieTemporal()
        { return this.serieTemporal; }
        

        //Cambiar nombre urgente.. obtenerDatosdeEvento (?
        //agregar que recibe un atributo ES
        //alcance, clasificacion, origen
        public EventoSismico(DateTime fechaHoraFin, DateTime fechaHoraOcurrencia, double latitudEpicentro,
            double latitudHipocentro, double longitudEpicentro, double longitudHipocentro, double valorMagnitud,
            AlcanceSismo alcanceSismo, ClasificacionSismo clasificacion, OrigenDeGeneracion origenGeneracion,
            CambioEstado cambioEstado, Estado estado, Empleado analistaSupervisor, MagnitudRichter magnitud)
        {
            this.fechaHoraFin = fechaHoraFin;
            this.fechaHoraOcurrencia = fechaHoraOcurrencia;
            this.latitudEpicentro = latitudEpicentro;
            this.latitudHipocentro = latitudHipocentro;
            this.longitudEpicentro = longitudEpicentro;
            this.longitudHipocentro = longitudHipocentro;
            this.valorMagnitud = valorMagnitud;
            this.alcanceSismo = alcanceSismo;
            this.clasificacion = clasificacion;
            this.origenGeneracion = origenGeneracion;
            this.cambiosEstado.Add(cambioEstado);
            this.estadoActual = estado;
            this.analistaSupervisor = analistaSupervisor;
            this.magnitud = magnitud;

            //Ver magnitud, falta lista de SeriesTemporales
            // Inicialización de listas
            this.cambiosEstado = new List<CambioEstado>();
            this.serieTemporal = new List<SerieTemporal>();
            // Agregar el cambio de estado inicial
            this.cambiosEstado.Add(cambioEstado);

        }
        public bool obtenerEventosSismicos()
        {
            //buscamos que sea autodetectado o pendiente de revision
            return estadoActual.esAmbitoEventoSismico()&& (estadoActual.esAutoDetectado()|| estadoActual.esPendienteDeRevision());
        }
        public void bloquear(Estado estado, DateTime fechaHoraInicio, Empleado analistaSupervisor)
        {
            for (int i = 0; i < cambiosEstado.Count; i++)
            {
                if (cambiosEstado[i].esEstadoActual())
                {
                    cambiosEstado[i].setFechaHoraFin();
                }
                
            }
            CambioEstado cambioBloqueado = new CambioEstado(fechaHoraInicio, null, estado, analistaSupervisor);
            agregarCambioEstado(cambioBloqueado);
        }

        public void rechazar(Estado estado, DateTime fechaHoraInicio, Empleado analistaSupervisor)
        {
            for (int i = 0; i < cambiosEstado.Count; i++)
            {
                if (cambiosEstado[i].esEstadoActual())
                {
                    cambiosEstado[i].setFechaHoraFin();
                }

            }
            CambioEstado cambioRechazado = new CambioEstado(fechaHoraInicio, null, estado, analistaSupervisor);
            agregarCambioEstado(cambioRechazado);
        }
        public void agregarCambioEstado(CambioEstado cambioEstado)
        {
            cambiosEstado.Add(cambioEstado);
            
        }

        public Estado getEstadoActual() 
        {
            return estadoActual;
        }

        public (string nombreAlcance, string nombreClasificacion, string nombreOrigen, double valorMagnitud, string estado) buscarDatosEvento()
        {
            string nombreAlcance = alcanceSismo.getNombre();
            string nombreClasificacion = clasificacion.getNombre();
            string nombreOrigen = origenGeneracion.getNombre();
            double valorMagnitud = getValorMagnitud();
            string estado = getCambiosEstado().Last().getEstado().getNombre();

            return (nombreAlcance, nombreClasificacion, nombreOrigen, valorMagnitud, estado);
        }
        public DataTable buscarSeriesTemporales3()
        {
            // Crear un nuevo DataTable en lugar de un DataGridView
            DataTable dt = new DataTable();

            // Añadir las columnas al DataTable
            dt.Columns.Add("Estacion", typeof(string)); 
            dt.Columns.Add("Muestra", typeof(string));
            dt.Columns.Add("Valores", typeof(string)); 

            // Validar si no tiene series temporales para que no se rompa
            if (serieTemporal == null || serieTemporal.Count == 0)
            {
                return dt; // Devuelve un DataTable vacío si no hay series
            }

            for (int i = 0; i < serieTemporal.Count; i++)
            {
                
                var filas = serieTemporal[i].getDatos2();

                foreach (var serie in filas)
                {
                    dt.Rows.Add(serie[0], serie[1], serie[2]);
                    
                }
            }
            return dt; // Devuelve el DataTable poblado
        }


        public void setAlcance(AlcanceSismo nuevoAlcance)
        {
            this.alcanceSismo = nuevoAlcance;
        }

        public void setOrigen(OrigenDeGeneracion nuevoOrigen)
        {
       
           this.origenGeneracion = nuevoOrigen;

        }
        public void setMagnitud(double nuevaMagnitud)
        {

            this.valorMagnitud = nuevaMagnitud;
        }
        public void setSerieTemporal(SerieTemporal serie)
        { serieTemporal.Add(serie); }

    }
}
