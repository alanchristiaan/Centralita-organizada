using System;
using System.ComponentModel;
using System.Windows.Forms;
using ModelosCentralita;

namespace CentralitaWF
{
    public partial class FrmMostrar : Form
    {
        private Centralita centralita;
        private TipoLlamada tipo;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TipoLlamada Tipo
        {
            set { this.tipo = value; }
        }

        public FrmMostrar()
        {
            InitializeComponent();
        }

        public FrmMostrar(Centralita centralita) : this()
        {
            this.centralita = centralita;
        }

        private void FrmMostrar_Load(object sender, EventArgs e)
        {
            #region Error
            //string info = string.Empty;

            //switch (this.tipo)
            //{
            //    case TipoLlamada.Local:
            //        info += "Total Local: $" + this.centralita.GananciaPorLocal;
            //        break;
            //    case TipoLlamada.Provincial:
            //        info += "Total Provincial: $" + this.centralita.GananciaPorProvincial;
            //        break;
            //    default:
            //        info += "Total: $" + this.centralita.GananciaPorTotal;
            //        break;
            //}

            //this.rtbMostrar.Text = info;
            #endregion

            this.rtbMostrar.Text = this.centralita.MostrarPorTipo(this.tipo);
        }
    }
}