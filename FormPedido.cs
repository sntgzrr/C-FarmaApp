using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace farmaApp
{
    public partial class FormPedido : Form
    {
        public FormPedido()
        {
            InitializeComponent();
        }
        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string tipo = cmbTipo.SelectedItem?.ToString();
            string cantidadTexto = txtCantidad.Text.Trim();
            int cantidad;

            string distribuidor = null;
            if (rbCofarma.Checked) distribuidor = "Cofarma";
            else if (rbEmpsephar.Checked) distribuidor = "Empsephar";
            else if (rbCemefar.Checked) distribuidor = "Cemefar";

            string direccion = "";
            if (chkPrincipal.Checked) direccion += "Calle de la Rosa n.28 ";
            if (chkSecundaria.Checked)
            {
                if (direccion != "") direccion += "y ";
                direccion += "Calle Alcazabilla n.3";
            }

            // Validaciones
            if (string.IsNullOrEmpty(nombre) || !IsAlphanumeric(nombre))
            {
                MessageBox.Show("Ingrese un nombre de medicamento válido (alfanumérico).");
                return;
            }
            if (string.IsNullOrEmpty(tipo))
            {
                MessageBox.Show("Seleccione un tipo de medicamento.");
                return;
            }
            if (!int.TryParse(cantidadTexto, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida (entero positivo).");
                return;
            }
            if (distribuidor == null)
            {
                MessageBox.Show("Seleccione un distribuidor.");
                return;
            }
            if (string.IsNullOrEmpty(direccion))
            {
                MessageBox.Show("Seleccione al menos una sucursal.");
                return;
            }

            // Abrir formulario de resumen
            FormResumen resumen = new FormResumen(distribuidor, nombre, tipo, cantidad, direccion);
            resumen.ShowDialog();
        }
        private bool IsAlphanumeric(string input)
        {
            foreach (char c in input)
            {
                if (!char.IsLetterOrDigit(c) && c != ' ')
                    return false;
            }
            return true;
        }
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cmbTipo.SelectedIndex = -1;
            txtCantidad.Clear();
            rbCofarma.Checked = rbEmpsephar.Checked = rbCemefar.Checked = false;
            chkPrincipal.Checked = chkSecundaria.Checked = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
