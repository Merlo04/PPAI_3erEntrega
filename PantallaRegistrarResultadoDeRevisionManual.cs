using PPAI2025DiseñoMasivo.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PPAI2025DiseñoMasivo
{
    public partial class PantallaRegistrarResultadoDeRevisionManual : Form
    {
        private GestorRegistrarResultadoDeRevisionManual gestor;
        private EventoSismico eventoSeleccionado;
        private string nombreAlcance;
        private string nombreClasificacion;
        private string nombreOrigen;
        private double valorMagnitud;
        private string estado;

        public PantallaRegistrarResultadoDeRevisionManual()
        {
            InitializeComponent();
            gestor = new GestorRegistrarResultadoDeRevisionManual(this);
            gestor.opcRegistrarResultadoRevisionManual();
        }


        internal void mostrarEventosSismicosSeleccionados(DataGridViewRow fila)
        {
            dgvEventosPendientes.Rows.Add(fila);

        }
        internal void tomarSeleccionEventoSismico()
        {
            //Una vez seleccionamos el eventoSismico, llamamos al gestor para mandarle el evento y mostramos lso datos
            DataTable dt = new DataTable();
            (dt, nombreAlcance, nombreClasificacion, nombreOrigen, valorMagnitud, estado) = gestor.tomaSeleccionEventoSismico(eventoSeleccionado);
            dgvEventoSeleccionado.DataSource = dt;
            lbl_Alcance.Text = lbl_Alcance.Text + "  " + nombreAlcance;
            lbl_Alcance.Visible = true;
            lbl_Clasificacion.Text = lbl_Clasificacion.Text + "  " + nombreClasificacion;
            lbl_Clasificacion.Visible = true;
            lbl_Estado.Text = lbl_Estado.Text + "  " + estado;
            lbl_Estado.Visible = true;
            lbl_Origen.Text = lbl_Origen.Text + "  " + nombreOrigen;
            lbl_Origen.Visible = true;
            txtbox_Alcance.Text = nombreAlcance;
            txtbox_Origen.Text = nombreOrigen;
            txtbox_Magnitud.Text = valorMagnitud.ToString();
            // hace que la última columna se estire hasta el borde
            dgvEventoSeleccionado.Columns[dgvEventoSeleccionado.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;



        }

        private void btn_revisar_Click(object sender, EventArgs e)
        //Metodo para revisar el click de cual es el evento seleccionado
        {
            dgvEventosPendientes.Visible = false;
            dgvEventoSeleccionado.Visible = true;
            lbl_eventosPtesRevision.Visible = false;
            lblEventoSeleccionado.Visible = true;
            btn_Confirmar.Visible = true;
            btn_Cancelar.Visible = false;
            btn_revisar.Visible = false;



            if (dgvEventosPendientes.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dgvEventosPendientes.SelectedRows[0];
                eventoSeleccionado = (EventoSismico)filaSeleccionada.Tag;


            }
            tomarSeleccionEventoSismico();
        }

        private void dgvEventosPendientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnModificarMagnitud_Click(object sender, EventArgs e)
        {
            string textoMagnitud = txtbox_Magnitud.Text;

            if (string.IsNullOrWhiteSpace(textoMagnitud))
            {
                MessageBox.Show("Por favor, ingresá un valor para la magnitud.");
                return;
            }

            if (!double.TryParse(textoMagnitud, out double valorMagnitud))
            {
                MessageBox.Show("La magnitud debe ser un número válido.");
                return;
            }


            gestor.tomarSeleccionModificacionMagnitud(valorMagnitud);
            MessageBox.Show($"Magnitud actualizada a: {eventoSeleccionado.getValorMagnitud()}");
            actualizarLabelsEventoSeleccionado();
        }




        private void tomarSeleccionAccionARealizar(object sender, EventArgs e)
        //Llamamos al gestor para mandarle la accion a realizar
        {

            gestor.tomarSeleccionAccionARealizar(eventoSeleccionado, cmb_Acciones.Text, cmb_Acciones.SelectedIndex);



        }

        public void solicitarVisualizacionMapaSismico()
        //No se desarrolla ya que no mostramos nada
        {
            btn_VisualizarMapa.Visible = true;
        }
        public void solicitarModificacionDatosSismo()
        {
            gbox_DatosAModificar.Visible = true;
        }
        public void solicitarAccionARealizar()
        {
            cmb_Acciones.Visible = true;
            lbl_acciones.Visible = true;
        }
        //Desarrollo de caminos alternativos, modificcar datos
        private void button1_Click(object sender, EventArgs e)
        {
            string textoAlcance = txtbox_Alcance.Text;

            if (string.IsNullOrWhiteSpace(textoAlcance))
            {
                MessageBox.Show("Por favor, ingresá un valor para el alcance.");
                return;
            }

            gestor.tomarSeleccionModificacionAlcance(textoAlcance);


            //AlcanceSismo nuevoAlcance = new AlcanceSismo(textoAlcance, "Descripcion nuevo alcance");
            //eventoSeleccionado.setAlcance(nuevoAlcance);
            MessageBox.Show($"Alcance actualizado a: {eventoSeleccionado.getAlcance().getNombre()}");

            actualizarLabelsEventoSeleccionado();
        }

        private void actualizarLabelsEventoSeleccionado()
        {
            lbl_Alcance.Text = "Alcance: " + eventoSeleccionado.getAlcance().getNombre();
            lbl_Clasificacion.Text = "Clasificación: " + eventoSeleccionado.getClasificacion().getNombre();
            lbl_Origen.Text = "Origen: " + eventoSeleccionado.getOrigen().getNombre();
        }

        private void btnModificarOrigen_Click(object sender, EventArgs e)
        {
            string textoOrigen = txtbox_Origen.Text;

            if (string.IsNullOrWhiteSpace(textoOrigen))
            {
                MessageBox.Show("Por favor, ingresá un valor para el origen.");
                return;
            }




            gestor.tomarSeleccionModificacionOrigen(textoOrigen);
            MessageBox.Show($"Origen actualizado a: {eventoSeleccionado.getOrigen().getNombre()}");
            actualizarLabelsEventoSeleccionado();
        }

        private void cmb_Acciones_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }



}
