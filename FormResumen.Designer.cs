using System;
using System.Windows.Forms;
namespace farmaApp
{
    partial class FormResumen
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblResumen;
        private Button btnCancelar;
        private Button btnEnviar;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblResumen = new Label();
            this.btnCancelar = new Button();
            this.btnEnviar = new Button();
            this.SuspendLayout();

            this.lblResumen.Location = new System.Drawing.Point(20, 20);
            this.lblResumen.Size = new System.Drawing.Size(300, 80);

            this.btnCancelar.Location = new System.Drawing.Point(20, 110);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            this.btnEnviar.Location = new System.Drawing.Point(120, 110);
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);

            this.ClientSize = new System.Drawing.Size(350, 150);
            this.Controls.Add(this.lblResumen);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnEnviar);
            this.ResumeLayout(false);
        }
    }
}
