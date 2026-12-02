using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ModelosCentralita;

namespace CentralitaWF
{
    public partial class FrmLlamador : Form
    {
        private Centralita centralita;
        private readonly Random random = new Random();

        public Centralita Centralita { get => centralita; }

        public FrmLlamador()
        {
            InitializeComponent();
        }

        // Si el formulario principal le pasa la Centralita al abrirlo, podés usar este constructor o asignar la propiedad:
        public FrmLlamador(Centralita centralita) : this()
        {
            this.centralita = centralita;
        }


        private void FrmLlamador_Load(object sender, EventArgs e)
        {
            this.cmbFranja.DataSource = Enum.GetValues(typeof(FranjaHoraria));
            this.cmbFranja.Enabled = false;
        }

        private void LimpiarCampos()
        {
            this.txtNroDestino.Clear();
            this.txtNroOrigen.Clear();

            if (this.cmbFranja.Items.Count > 0)
            {
                this.cmbFranja.SelectedIndex = 0;
            }

            this.cmbFranja.Enabled = false;
        }

        // Metodo numpad asterisco y numeral
        private void BotonTeclado_Click(object sender, EventArgs e)
        {
            if (sender is Button boton)
            {
                if (boton.Text == "*")
                {
                    MessageBox.Show(
                        "El carácter '*' no está permitido.",
                        "Carácter no válido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (boton.Text == "#" && !string.IsNullOrEmpty(this.txtNroDestino.Text))
                {
                    MessageBox.Show(
                        "El carácter '#' solo se puede ingresar al principio del número de destino.",
                        "Posición no válida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                this.txtNroDestino.Text += boton.Text;
            }
        }

        private bool ValidarDatosLlamada(string origen, string destino)
        {
            bool noEstanVacios = !string.IsNullOrWhiteSpace(origen) && !string.IsNullOrWhiteSpace(destino);
            bool sinAsterisco = !origen.Contains("*") && !destino.Contains("*");
            bool sinNumeralEnOrigen = !origen.Contains("#");
            bool numeralSoloAlPrincipio = destino.IndexOf('#') <= 0;

            if (!noEstanVacios)
            {
                MessageBox.Show(
                    "Debe ingresar un número de origen y un número de destino.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else if (!sinAsterisco)
            {
                MessageBox.Show(
                    "El carácter '*' no está permitido en el número de origen ni en el de destino.",
                    "Carácter no válido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else if (!sinNumeralEnOrigen)
            {
                MessageBox.Show(
                    "El carácter '#' no está permitido en el número de origen.",
                    "Carácter no válido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else if (!numeralSoloAlPrincipio)
            {
                MessageBox.Show(
                    "El carácter '#' solo se puede ingresar al principio del número de destino.",
                    "Posición no válida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            return noEstanVacios && sinAsterisco && sinNumeralEnOrigen && numeralSoloAlPrincipio;
        }

        // Metodo Boton llamar
        private void btnLlamar_Click(object sender, EventArgs e)
        {
            string origen = this.txtNroOrigen.Text.Trim();
            string destino = this.txtNroDestino.Text.Trim();

            if (!ValidarDatosLlamada(origen, destino))
            {
                return;
            }

            if (this.centralita is null)
            {
                MessageBox.Show(
                    "No hay una instancia de Centralita asociada al formulario.",
                    "Error de configuración",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            try
            {
                float duracion = this.random.Next(1, 51);
                Llamada nuevaLlamada;

                if (destino.StartsWith("#"))
                {
                    FranjaHoraria franjaSeleccionada = (FranjaHoraria)this.cmbFranja.SelectedItem;
                    nuevaLlamada = new Provincial(duracion, franjaSeleccionada, destino, origen);
                }
                else
                {
                    float costoUnidad = this.random.Next(1, 10);
                    nuevaLlamada = new Local(duracion, destino, origen, costoUnidad);
                }

                this.centralita = this.centralita + nuevaLlamada;

                MessageBox.Show(
                    "Llamada registrada correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimpiarCampos();
            }
            catch (CentralitaException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error de registro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Metodo Numeral en txtOrigen
        private void txtNroOrigen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '#')
            {
                e.Handled = true;
                MessageBox.Show(
                    "El carácter '#' no está permitido en el número de origen.",
                    "Carácter no válido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Metodo Numeral nro destino
        private void txtNroDestino_TextChanged(object sender, EventArgs e)
        {
            bool esProvincial = this.txtNroDestino.Text.StartsWith("#");
            this.cmbFranja.Enabled = esProvincial;

            if (!esProvincial && this.cmbFranja.Items.Count > 0)
            {
                this.cmbFranja.SelectedIndex = 0;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}