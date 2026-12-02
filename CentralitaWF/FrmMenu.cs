using System;
using System.Windows.Forms;
using ModelosCentralita;

namespace CentralitaWF
{
    public partial class FrmMenu : Form
    {
        private Centralita centralita;

        public FrmMenu()
        {
            InitializeComponent();
            this.centralita = new Centralita("Centralita");
        }

        private void btnGenerarLlamada_Click(object sender, EventArgs e)
        {
            using (FrmLlamador frmLlamador = new FrmLlamador(this.centralita))
            {
                frmLlamador.ShowDialog(this);
                this.centralita = frmLlamador.Centralita;
            }
        }

        private void btnFacturacionTotal_Click(object sender, EventArgs e)
        {
            AbrirFacturacion(TipoLlamada.Todas);
        }

        private void btnFacturacionLocal_Click(object sender, EventArgs e)
        {
            AbrirFacturacion(TipoLlamada.Local);
        }

        private void btnFacturacionProvincial_Click(object sender, EventArgs e)
        {
            AbrirFacturacion(TipoLlamada.Provincial);
        }

        private void AbrirFacturacion(TipoLlamada tipo)
        {
            using (FrmMostrar frmMostrar = new FrmMostrar(this.centralita))
            {
                frmMostrar.Tipo = tipo;
                frmMostrar.ShowDialog(this);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}