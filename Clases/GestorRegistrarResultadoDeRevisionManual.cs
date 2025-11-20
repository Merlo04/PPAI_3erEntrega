using PPAI2025DiseñoMasivo.Patrones;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Clases
{
    internal class GestorRegistrarResultadoDeRevisionManual
    {
        DateTime fechaActual;


        //private Estado estadoSeleccionado;
        public PantallaRegistrarResultadoDeRevisionManual PantallaAsociada;
        private List<EventoSismico> arrayEventosSismicos = new List<EventoSismico>();
        private List<EventoSismico> arrayEventosAutoDetPtes = new List<EventoSismico>();
        private List<EventoSismico> arrayEventosOrdenados = new List<EventoSismico>();
        private EventoSismico eventoSeleccionado;
        private List<Estado> arrayEstados = new List<Estado>();
        private Empleado empleado;
        private Estado estadoSeleccionado;
        private Sesion sesionActual;
        private string nombreAlcance;
        private string nombreClasificacion;
        private string nombreOrigen;
        private double valorMagnitud;
        private string estado;

        public GestorRegistrarResultadoDeRevisionManual(PantallaRegistrarResultadoDeRevisionManual pantalla)
        {
            PantallaAsociada = pantalla;
        }
        public void opcRegistrarResultadoRevisionManual()
        {
            cargarObj();
            buscarDatosSismicos();
        }
        public IIterator<EventoSismico> crearIterador()
        {
            //metodo self que crear la collection concreta de eventos sismicos y crea el iterador 
            Collection coleccion = new CollectionEventosSismicos(arrayEventosSismicos);
            IIterator<EventoSismico> iterador = coleccion.CreateIterator();
            return iterador;
        }
        public void buscarDatosSismicos()
        {
            
            
            IIterator<EventoSismico> iterador = crearIterador();
            //Recorremos el array
            iterador.Primero();
            while (!iterador.IsDone())
            {
                var evento = iterador.CurrentEvento();
                if (iterador.comprobarFiltro())
                {
                    arrayEventosAutoDetPtes.Add(evento);
                }
                
                iterador.Siguiente();
            }
            

            /*
            for (int i = 0; i < arrayEventosSismicos.Count; i++)
            {


                if (arrayEventosSismicos[i].obtenerEventosSismicos())
                {
                    arrayEventosAutoDetPtes.Add(arrayEventosSismicos[i]);

                }
                
            }*/
            arrayEventosOrdenados = ordenarPorFechaYHoraDeOcurrencia(arrayEventosAutoDetPtes);
            //ver si ejecutar la pantalla aca, en el ordenar por fecha o en el opcregistrarresultado
            foreach (var evento in arrayEventosAutoDetPtes)
            {
                // Crear una nueva fila
                DataGridViewRow fila = new DataGridViewRow();

                // Crear y asignar las celdas con los datos correspondientes
                DataGridViewTextBoxCell celdaFechaHora = new DataGridViewTextBoxCell();
                celdaFechaHora.Value = evento.getFechaHoraOcurrencia();
                fila.Cells.Add(celdaFechaHora);

                DataGridViewTextBoxCell celdaLatitudEpicentro = new DataGridViewTextBoxCell();
                celdaLatitudEpicentro.Value = evento.getLatitudEpicentro();
                fila.Cells.Add(celdaLatitudEpicentro);

                DataGridViewTextBoxCell celdaLatitudHipocentro = new DataGridViewTextBoxCell();
                celdaLatitudHipocentro.Value = evento.getLatitudHipocentro();
                fila.Cells.Add(celdaLatitudHipocentro);

                DataGridViewTextBoxCell celdaLongitudEpicentro = new DataGridViewTextBoxCell();
                celdaLongitudEpicentro.Value = evento.getLongitudEpicentro();
                fila.Cells.Add(celdaLongitudEpicentro);

                DataGridViewTextBoxCell celdaLongitudHipocentro = new DataGridViewTextBoxCell();
                celdaLongitudHipocentro.Value = evento.getLongitudHipocentro();
                fila.Cells.Add(celdaLongitudHipocentro);

                DataGridViewTextBoxCell celdaValorMagnitud = new DataGridViewTextBoxCell();
                celdaValorMagnitud.Value = evento.getValorMagnitud();
                fila.Cells.Add(celdaValorMagnitud);

                DataGridViewTextBoxCell celdaEstado = new DataGridViewTextBoxCell();
                celdaEstado.Value = evento.getEstadoActual().getNombre();
                fila.Cells.Add(celdaEstado);

                //guarda el objeto original en la fila
                fila.Tag = evento;
                // Agregar la fila al DataGridView
                PantallaAsociada.mostrarEventosSismicosSeleccionados(fila);

            }
            //PantallaAsociada.mostrarEventosSismicosSeleccionados(arrayEventosOrdenados);
            //
            //buscarDatosEvento(eventoSeleccionado);
        }

        public List<EventoSismico> ordenarPorFechaYHoraDeOcurrencia(List<EventoSismico> eventos)
        {
            //Metodo para ordenar por fecha y hora de la lista de eventos sismicos
            eventos.Sort((e1, e2) => e1.getFechaHoraOcurrencia().CompareTo(e2.getFechaHoraOcurrencia()));
            return eventos;

        }

        public void buscarEstadoParaAsignar(EventoSismico e, string estadoBuscado)
        {
            //En el evento seleccionado pasado como parametro y el estado buscado
            // Lo agregamos al array que colecta todos los estados
            Estado estado = arrayEstados[0]; //ver
            for (int i = 0; i < arrayEstados.Count; i++)
            {
                if (estadoBuscado=="bloquear" && arrayEstados[i].esAmbitoEventoSismico() && arrayEstados[i].esBloqueado())
                {
                    estado = arrayEstados[i];
                    break;
                }
                else
                {
                    if(estadoBuscado == "Rechazar" && arrayEstados[i].esAmbitoEventoSismico() && arrayEstados[i].esRechazado())
                    {  estado = arrayEstados[i];
                    break; }

                }    
                    
            }

            estadoSeleccionado = estado;
      
            
        }

        public void  getFechaHoraActual()
        {
             fechaActual = DateTime.Now;
        }
        public void ObtenerUsuarioLogueado()
        {
             empleado = sesionActual.getUsuario();
        }

        public (DataTable, string, string, string, double, string) buscarDatosEvento(EventoSismico e) 
        {
            //Le pasamos el evento seleccionado y buscamos los datos para retornalo junto con Series temporales
            DataTable dt = new DataTable();
            (nombreAlcance, nombreClasificacion, nombreOrigen, valorMagnitud, estado) = e.buscarDatosEvento();
            dt= buscarSeriesTemporales(eventoSeleccionado);
            return (dt, nombreAlcance, nombreClasificacion,nombreOrigen, valorMagnitud, estado);

        }

        public DataTable buscarSeriesTemporales(EventoSismico e)
        {
            //Creamos una dataTable para agregar las series temporales, a su vez llamamos el CU generar sismograma
            //y los metodos de la pantalla de solotiacion
            DataTable dt = new DataTable(); 
            dt = e.buscarSeriesTemporales3();
            llamarCUGenerarSismograma();
            PantallaAsociada.solicitarVisualizacionMapaSismico();
            PantallaAsociada.solicitarAccionARealizar();
            PantallaAsociada.solicitarModificacionDatosSismo();
            return dt;
        }



       public void llamarCUGenerarSismograma()
        {
            //nothing
        }

        public void tomarSeleccionModificacionAlcance(string nomAlcance)
        {
            AlcanceSismo nuevoAlcance = new AlcanceSismo(nomAlcance, "Descripcion por defecto");
            eventoSeleccionado.setAlcance(nuevoAlcance);
        }
        public void tomarSeleccionModificacionOrigen(string nomOrigen)
        {
            //metodo para setear el nuevo origen
            OrigenDeGeneracion nuevoOrigen = new OrigenDeGeneracion(nomOrigen, "Descripcion por defecto");
            eventoSeleccionado.setOrigen(nuevoOrigen);
        }
        public void tomarSeleccionModificacionMagnitud(double numMagnitud)
        {
            //Metodo para setear la nueva magnitud
        
            eventoSeleccionado.setMagnitud(numMagnitud);
        }



        public (DataTable, string, string, string, double, string) tomaSeleccionEventoSismico(EventoSismico evento)
            //Metodo donde seleccionamos el evento sismico, devuelve la datatable con los datos de muestra
            // y tambien los parametros pedidos, alcance clasificacion nombre origen y valor magnitud
        {
            //Creamos la datatable, para despues agregar los datos del evento seleccionado
            //al disparar este evento, le asignamos el estado a bloqueado, por eso se busca el estado bloquear
            
            DataTable dt = new DataTable();
            eventoSeleccionado = evento;
            buscarEstadoParaAsignar(evento, "bloquear");
            getFechaHoraActual();
            ObtenerUsuarioLogueado();
            evento.bloquear(estadoSeleccionado, fechaActual, empleado);
            
            //Retornamos la dt y los valores
            (dt, nombreAlcance, nombreClasificacion, nombreOrigen, valorMagnitud, estado) = buscarDatosEvento(eventoSeleccionado);
            //3 metodos de pantalla
            return (dt, nombreAlcance, nombreClasificacion, nombreOrigen, valorMagnitud, estado);
        }

        public void tomarSeleccionAccionARealizar(EventoSismico evento, string accion, int valorOpc)
            //Metodo que se le pasa el evento seleccionado, la accion a realizar (en este caso rechazar,
            // la accion que viene del comboBox y el index para validar que existan los datos
        {
            if (validarQueExistanDatos(evento, valorOpc))
            {   
                //Validacion que exista origen, alcance magnitud y que tenga opcion seleccionada
                MessageBox.Show("Los datos ingresados son inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PantallaAsociada.Show();
            }
            else
            {
                //buscamos el estado traido con el parametro eventoSeleccionado y accion que es obtenida del cmb
                //Se hace el getFecha para registrarlo en el estado nuevo, igual que el empleado logueado
                string accionTrim = accion.Trim();
                if (accionTrim == "Rechazar")
                {
                    buscarEstadoParaAsignar(evento, accion);
                    getFechaHoraActual();
                    ObtenerUsuarioLogueado();
                    evento.rechazar(estadoSeleccionado, fechaActual, empleado);
                    MessageBox.Show($"Evento Rechazado con exito");
                    finCU();
                }

                if (accionTrim == "Solicitar revision")
                {
                    MessageBox.Show($"Funcion no implementada");
                    finCU();
                }

                if (accionTrim == "Confirmar")
                {
                    MessageBox.Show($"Evento Confirmado con exito");
                    finCU();
                }
            }

            
            
        }

        public bool validarQueExistanDatos(EventoSismico eventoSeleccionado, int valorOpc)
        {
            //Metodo para validar que tenga alcance,origen, magnitud, el valorOpc es el index del cmbBox
            return (eventoSeleccionado.getAlcance() == null || eventoSeleccionado.getOrigen() == null || eventoSeleccionado.getValorMagnitud() == null || valorOpc == -1);      
        }

        public void finCU()
        {
            PantallaAsociada.Close();
        }


        public void cargarObj()
        {
            // --------------------------------------------------------------------------------------------
            // Método para cargar todos los datos. En versiones futuras se reemplazará con persistencia a BD
            // --------------------------------------------------------------------------------------------
            List<EventoSismico> eventos = new List<EventoSismico>();
            Empleado analista = new Empleado("Pérez", "perez@mail.com", "Lucía", 3519876543);

            // Estados disponibles
            Estado estado1 = new Estado("Evento Sismico", "Auto detectado");
            Estado estado2 = new Estado("Evento Sismico", "Pendiente de revision");
            Estado estado3 = new Estado("Evento Sismico", "Bloqueado");

            // --------------------------------------------------------------------------------------------
            // EVENTOS SÍSMICOS
            // --------------------------------------------------------------------------------------------

            // Evento 1 - Córdoba (Auto detectado)
            CambioEstado cambio1 = new CambioEstado(new DateTime(2023, 10, 5, 15, 30, 0), new DateTime(2023, 10, 5, 15, 30, 0), estado1, analista);
            EventoSismico evento1 = new EventoSismico(
                new DateTime(2023, 10, 6, 15, 30, 0), new DateTime(2023, 10, 5, 15, 30, 0),
                -31.42, -31.42, -64.18, -64.18, 4.7,
                new AlcanceSismo("Urbano", "Afecta una ciudad puntual"),
                new ClasificacionSismo(0, 70, "Superficial"),
                new OrigenDeGeneracion("Tectónico", "Por placas en subducción"),
                cambio1, estado1, analista, new MagnitudRichter(4.2, "R1"));
            eventos.Add(evento1);

            // Evento 2 - Mendoza (Pendiente de revisión)
            CambioEstado cambio2 = new CambioEstado(new DateTime(2024, 01, 12, 09, 00, 0), new DateTime(2024, 01, 12, 09, 00, 0), estado2, analista);
            EventoSismico evento2 = new EventoSismico(
                new DateTime(2024, 01, 13, 09, 00, 0), new DateTime(2024, 01, 12, 09, 00, 0),
                -33.15, -33.15, -69.35, -69.35, 6.2,
                new AlcanceSismo("Regional", "Impacto en varias provincias"),
                new ClasificacionSismo(300, 700, "Profundo"),
                new OrigenDeGeneracion("Volcánico", "Asociado a actividad magmática"),
                cambio2, estado2, analista, new MagnitudRichter(6.2, "R2"));
            eventos.Add(evento2);

            // Evento 3 - Buenos Aires (Bloqueado)
            CambioEstado cambio3 = new CambioEstado(new DateTime(2023, 12, 3, 02, 45, 0), new DateTime(2023, 12, 3, 02, 45, 0), estado3, analista);
            EventoSismico evento3 = new EventoSismico(
                new DateTime(2023, 12, 4, 02, 45, 0), new DateTime(2023, 12, 3, 02, 45, 0),
                -35.00, -35.00, -60.00, -60.00, 5.5,
                new AlcanceSismo("Suburbano", "Alcanza zonas rurales cercanas"),
                new ClasificacionSismo(70, 300, "Intermedio"),
                new OrigenDeGeneracion("Antrópico", "Por actividad humana"),
                cambio3, estado3, analista, new MagnitudRichter(5.5, "R3"));
            eventos.Add(evento3);

            // Evento 4 - Jujuy (Auto detectado)
            CambioEstado cambio4 = new CambioEstado(new DateTime(2023, 8, 15, 8, 0, 0), new DateTime(2023, 8, 15, 8, 0, 0), estado1, analista);
            EventoSismico evento4 = new EventoSismico(
                new DateTime(2023, 8, 16, 8, 0, 0), new DateTime(2023, 8, 15, 8, 0, 0),
                -24.18, -24.18, -65.30, -65.30, 3.8,
                new AlcanceSismo("Local", "Zona puntual en la provincia"),
                new ClasificacionSismo(0, 70, "Superficial"),
                new OrigenDeGeneracion("Tectónico", "Pequeño movimiento de falla"),
                cambio4, estado1, analista, new MagnitudRichter(3.8, "R4"));
            eventos.Add(evento4);

            // Evento 5 - San Juan (Pendiente de revisión)
            CambioEstado cambio5 = new CambioEstado(new DateTime(2023, 9, 10, 20, 15, 0), new DateTime(2023, 9, 10, 20, 15, 0), estado2, analista);
            EventoSismico evento5 = new EventoSismico(
                new DateTime(2023, 9, 11, 20, 15, 0), new DateTime(2023, 9, 10, 20, 15, 0),
                -31.53, -31.53, -68.52, -68.52, 5.9,
                new AlcanceSismo("Departamental", "Afecta departamentos cercanos"),
                new ClasificacionSismo(100, 300, "Intermedio"),
                new OrigenDeGeneracion("Volcánico", "Actividad secundaria"),
                cambio5, estado2, analista, new MagnitudRichter(5.9, "R5"));
            eventos.Add(evento5);

            // Evento 6 - Salta (Auto detectado)
            CambioEstado cambio6 = new CambioEstado(new DateTime(2024, 2, 10, 4, 30, 0), new DateTime(2024, 2, 10, 4, 30, 0), estado1, analista);
            EventoSismico evento6 = new EventoSismico(
                new DateTime(2024, 2, 11, 4, 30, 0), new DateTime(2024, 2, 10, 4, 30, 0),
                -24.78, -24.78, -65.41, -65.41, 4.1,
                new AlcanceSismo("Local", "Zona puntual en la provincia"),
                new ClasificacionSismo(0, 70, "Superficial"),
                new OrigenDeGeneracion("Tectónico", "Movimiento leve en falla del norte"),
                cambio6, estado1, analista, new MagnitudRichter(4.1, "R6"));
            eventos.Add(evento6);

            // Evento 7 - Neuquén (Pendiente de revisión)
            CambioEstado cambio7 = new CambioEstado(new DateTime(2024, 3, 22, 11, 15, 0), new DateTime(2024, 3, 22, 11, 15, 0), estado2, analista);
            EventoSismico evento7 = new EventoSismico(
                new DateTime(2024, 3, 23, 11, 15, 0), new DateTime(2024, 3, 22, 11, 15, 0),
                -38.95, -38.95, -68.06, -68.06, 5.3,
                new AlcanceSismo("Departamental", "Afecta departamentos cercanos"),
                new ClasificacionSismo(70, 300, "Intermedio"),
                new OrigenDeGeneracion("Volcánico", "Actividad magmática menor"),
                cambio7, estado2, analista, new MagnitudRichter(5.3, "R7"));
            eventos.Add(evento7);

            // Evento 8 - Catamarca (Auto detectado)
            CambioEstado cambio8 = new CambioEstado(new DateTime(2024, 4, 9, 19, 45, 0), new DateTime(2024, 4, 9, 19, 45, 0), estado1, analista);
            EventoSismico evento8 = new EventoSismico(
                new DateTime(2024, 4, 10, 19, 45, 0), new DateTime(2024, 4, 9, 19, 45, 0),
                -28.47, -28.47, -65.79, -65.79, 3.9,
                new AlcanceSismo("Suburbano", "Alcanza zonas rurales cercanas"),
                new ClasificacionSismo(0, 70, "Superficial"),
                new OrigenDeGeneracion("Tectónico", "Fractura leve en zona serrana"),
                cambio8, estado1, analista, new MagnitudRichter(3.9, "R8"));
            eventos.Add(evento8);

            // Evento 9 - Tierra del Fuego (Bloqueado)
            CambioEstado cambio9 = new CambioEstado(new DateTime(2024, 5, 18, 22, 10, 0), new DateTime(2024, 5, 18, 22, 10, 0), estado3, analista);
            EventoSismico evento9 = new EventoSismico(
                new DateTime(2024, 5, 19, 22, 10, 0), new DateTime(2024, 5, 18, 22, 10, 0),
                -54.8, -54.8, -68.3, -68.3, 4.9,
                new AlcanceSismo("Regional", "Impacto en varias provincias"),
                new ClasificacionSismo(300, 700, "Profundo"),
                new OrigenDeGeneracion("Antrópico", "Interferencia por pruebas submarinas"),
                cambio9, estado3, analista, new MagnitudRichter(4.9, "R9"));
            eventos.Add(evento9);

            // --------------------------------------------------------------------------------------------
            // AGREGAR A LISTAS GLOBALES
            // --------------------------------------------------------------------------------------------
            arrayEstados.AddRange(new[] { estado1, estado2, estado3 });
            arrayEventosSismicos.AddRange(eventos);

            // --------------------------------------------------------------------------------------------
            // TIPOS DE DATOS Y ESTACIONES
            // --------------------------------------------------------------------------------------------
            TipoDeDato velocidadOnda = new TipoDeDato("Velocidad de onda", "m/s", "5000");
            TipoDeDato frecuenciaOnda = new TipoDeDato("Frecuencia de onda", "Hz", "20");
            TipoDeDato longitudOnda = new TipoDeDato("Longitud de onda", "m", "100");

            // Estaciones sismológicas (una por evento)
            List<EstacionSismologica> estaciones = new List<EstacionSismologica>
    {
        new EstacionSismologica("ST001 ", "DOC-2024-A1", DateTime.Now, -31.4201, -64.1888, "Estación Córdoba", 123),
        new EstacionSismologica("ST002 ", "DOC-2024-B1", DateTime.Now, -33.156, -69.345, "Estación Mendoza", 124),
        new EstacionSismologica("ST003 ", "DOC-2024-C1", DateTime.Now, -35.0, -60.0, "Estación Buenos Aires", 125),
        new EstacionSismologica("ST004 ", "DOC-2024-D1", DateTime.Now, -24.18, -65.30, "Estación Jujuy", 126),
        new EstacionSismologica("ST005 ", "DOC-2024-E1", DateTime.Now, -31.53, -68.52, "Estación San Juan", 127),
        new EstacionSismologica("ST006 ", "DOC-2024-F1", DateTime.Now, -24.78, -65.41, "Estación Salta", 128),
        new EstacionSismologica("ST007 ", "DOC-2024-G1", DateTime.Now, -38.95, -68.06, "Estación Neuquén", 129),
        new EstacionSismologica("ST008 ", "DOC-2024-H1", DateTime.Now, -28.47, -65.79, "Estación Catamarca", 130),
        new EstacionSismologica("ST009 ", "DOC-2024-I1", DateTime.Now, -54.8, -68.3, "Estación Tierra del Fuego", 131)
    };

            // --------------------------------------------------------------------------------------------
            // SERIES TEMPORALES Y MUESTRAS (una por evento)
            // --------------------------------------------------------------------------------------------
            for (int i = 0; i < eventos.Count; i++)
            {
                List<MuestraSismica> muestras = new List<MuestraSismica>
        {
            new MuestraSismica(DateTime.Now.AddMinutes(-10), new List<DetalleMuestraSismica>
            {
                new DetalleMuestraSismica((4800 + i * 100).ToString(), velocidadOnda),
                new DetalleMuestraSismica((18 + i).ToString(), frecuenciaOnda),
                new DetalleMuestraSismica((95 + i * 2).ToString(), longitudOnda)
            }),
            new MuestraSismica(DateTime.Now.AddMinutes(-5), new List<DetalleMuestraSismica>
            {
                new DetalleMuestraSismica((4700 + i * 90).ToString(), velocidadOnda),
                new DetalleMuestraSismica((19 + i).ToString(), frecuenciaOnda),
                new DetalleMuestraSismica((97 + i).ToString(), longitudOnda)
            }),
            new MuestraSismica(DateTime.Now, new List<DetalleMuestraSismica>
            {
                new DetalleMuestraSismica((4600 + i * 80).ToString(), velocidadOnda),
                new DetalleMuestraSismica((20 + i).ToString(), frecuenciaOnda),
                new DetalleMuestraSismica((98 + i).ToString(), longitudOnda)
            })
        };

                Sismografo sismografo = new Sismografo(DateTime.Now.AddYears(-1), $"SMG-{i + 1:000}", $"SN-45678{i}", estaciones[i]);
                SerieTemporal serie = new SerieTemporal("Alta", DateTime.Now.AddMinutes(-10), DateTime.Now, 5.0 + i, muestras, eventos[i].getEstadoActual(), sismografo);
                eventos[i].setSerieTemporal(serie);
            }

            // --------------------------------------------------------------------------------------------
            // SESIÓN ACTUAL
            // --------------------------------------------------------------------------------------------
            Usuario usuario = new Usuario("234", "pereza", analista);
            sesionActual = new Sesion("actual", DateTime.Now, null, usuario);

            Console.WriteLine("✅ Se cargaron 9 eventos sísmicos con sus series, muestras, detalles y estaciones.");
        }
    }

}
