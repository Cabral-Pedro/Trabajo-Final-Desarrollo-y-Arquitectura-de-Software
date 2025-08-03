using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioGestor : Form
    {
        public FormularioGestor()
        {
            InitializeComponent();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            var form = new FormularioProductos();
            form.ShowDialog();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            var form = new FormularioProveedores();
            form.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            var form = new FormularioClientes();
            form.ShowDialog();
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            var form = new FormularioCategorias();
            form.ShowDialog();
        }
    }
}
