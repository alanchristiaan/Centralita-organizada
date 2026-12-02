namespace CentralitaWF
{
    partial class FrmMostrar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbMostrar = new RichTextBox();
            SuspendLayout();
            // 
            // rtbMostrar
            // 
            rtbMostrar.BackColor = SystemColors.Window;
            rtbMostrar.Dock = DockStyle.Fill;
            rtbMostrar.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbMostrar.Location = new Point(0, 0);
            rtbMostrar.Name = "rtbMostrar";
            rtbMostrar.ReadOnly = true;
            rtbMostrar.Size = new Size(444, 301);
            rtbMostrar.TabIndex = 0;
            rtbMostrar.Text = "";
            // 
            // FrmMostrar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 301);
            Controls.Add(rtbMostrar);
            MaximizeBox = false;
            Name = "FrmMostrar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Centralita - Facturacion";
            Load += FrmMostrar_Load;
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbMostrar;
    }
}