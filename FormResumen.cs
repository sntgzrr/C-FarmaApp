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
    public partial class FormResumen : Form
    {
        private string distribuidor;
        private string nombre;
        private string tipo;
        private int cantidad;
        private string direccion;
        public FormResumen(string distribuidor, string nombre, string tipo, int cantidad, string direccion)
        {
            InitializeComponent();

            this.distribuidor = distribuidor;
            this.nombre = nombre;
            this.tipo = tipo;
            this.cantidad = cantidad;
            this.direccion = direccion;

            this.Text = $"Pedido al distribuidor {distribuidor}";
            lblResumen.Text = $"{cantidad} unidades del {tipo} {nombre}\nPara la farmacia situada en {direccion}";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pedido enviado");
            this.Close();
        }
    }
}
