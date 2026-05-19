using System.Windows.Forms;

namespace farmaApp
{
    partial class FormPedido
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNombre;
        private ComboBox cmbTipo;
        private TextBox txtCantidad;
        private RadioButton rbCofarma;
        private RadioButton rbEmpsephar;
        private RadioButton rbCemefar;
        private CheckBox chkPrincipal;
        private CheckBox chkSecundaria;
        private Button btnConfirmar;
        private Button btnBorrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.rbCofarma = new System.Windows.Forms.RadioButton();
            this.rbEmpsephar = new System.Windows.Forms.RadioButton();
            this.rbCemefar = new System.Windows.Forms.RadioButton();
            this.chkPrincipal = new System.Windows.Forms.CheckBox();
            this.chkSecundaria = new System.Windows.Forms.CheckBox();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(86, 30);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 22);
            this.txtNombre.TabIndex = 0;
            // 
            // cmbTipo
            // 
            this.cmbTipo.Items.AddRange(new object[] {
            "Analgesico",
            "Analeptico",
            "Anestesico",
            "Antiacido",
            "Antidepresivo",
            "Antibiotico"});
            this.cmbTipo.Location = new System.Drawing.Point(86, 69);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(200, 24);
            this.cmbTipo.TabIndex = 1;
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(86, 108);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(200, 22);
            this.txtCantidad.TabIndex = 2;
            // 
            // rbCofarma
            // 
            this.rbCofarma.Location = new System.Drawing.Point(20, 150);
            this.rbCofarma.Name = "rbCofarma";
            this.rbCofarma.Size = new System.Drawing.Size(104, 24);
            this.rbCofarma.TabIndex = 3;
            this.rbCofarma.Text = "Cofarma";
            // 
            // rbEmpsephar
            // 
            this.rbEmpsephar.Location = new System.Drawing.Point(130, 150);
            this.rbEmpsephar.Name = "rbEmpsephar";
            this.rbEmpsephar.Size = new System.Drawing.Size(104, 24);
            this.rbEmpsephar.TabIndex = 4;
            this.rbEmpsephar.Text = "Empsephar";
            // 
            // rbCemefar
            // 
            this.rbCemefar.Location = new System.Drawing.Point(259, 150);
            this.rbCemefar.Name = "rbCemefar";
            this.rbCemefar.Size = new System.Drawing.Size(104, 24);
            this.rbCemefar.TabIndex = 5;
            this.rbCemefar.Text = "Cemefar";
            // 
            // chkPrincipal
            // 
            this.chkPrincipal.Location = new System.Drawing.Point(20, 190);
            this.chkPrincipal.Name = "chkPrincipal";
            this.chkPrincipal.Size = new System.Drawing.Size(104, 24);
            this.chkPrincipal.TabIndex = 6;
            this.chkPrincipal.Text = "Principal";
            // 
            // chkSecundaria
            // 
            this.chkSecundaria.Location = new System.Drawing.Point(130, 190);
            this.chkSecundaria.Name = "chkSecundaria";
            this.chkSecundaria.Size = new System.Drawing.Size(104, 24);
            this.chkSecundaria.TabIndex = 7;
            this.chkSecundaria.Text = "Secundaria";
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.Location = new System.Drawing.Point(20, 230);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(75, 23);
            this.btnConfirmar.TabIndex = 8;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(120, 230);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(75, 23);
            this.btnBorrar.TabIndex = 9;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(17, 33);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(56, 16);
            this.lblNombre.TabIndex = 10;
            this.lblNombre.Text = "Nombre";
            this.lblNombre.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(17, 72);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(35, 16);
            this.lblTipo.TabIndex = 11;
            this.lblTipo.Text = "Tipo";
            this.lblTipo.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(17, 114);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(61, 16);
            this.lblCantidad.TabIndex = 12;
            this.lblCantidad.Text = "Cantidad";
            // 
            // FormPedido
            // 
            this.ClientSize = new System.Drawing.Size(643, 300);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.rbCofarma);
            this.Controls.Add(this.rbEmpsephar);
            this.Controls.Add(this.rbCemefar);
            this.Controls.Add(this.chkPrincipal);
            this.Controls.Add(this.chkSecundaria);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.btnBorrar);
            this.Name = "FormPedido";
            this.Text = "Pedido de Medicamentos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label lblNombre;
        private Label lblTipo;
        private Label lblCantidad;
    }
}
