namespace PPAI2025DiseñoMasivo
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void opcRegistrarResultadoDeRevisionManual_Click(object sender, EventArgs e)
        {
            this.Hide();
            PantallaRegistrarResultadoDeRevisionManual pantalla = new PantallaRegistrarResultadoDeRevisionManual();
            pantalla.Show();
        }
    }
}