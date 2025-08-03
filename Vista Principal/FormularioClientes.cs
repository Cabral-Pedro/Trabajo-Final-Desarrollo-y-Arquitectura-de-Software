using Controladora;
using Modelo;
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

    public partial class FormularioClientes : Form
    {
        private readonly ControladoraClientes controladora = new ControladoraClientes();

        public FormularioClientes()
        {
            InitializeComponent();
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = controladora.ObtenerTodos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new FormularioEditarClientes();
            if (form.ShowDialog() == DialogResult.OK)
            {
                controladora.AgregarCliente(form.ClienteEditado, out string mensaje);
                MessageBox.Show(mensaje);
                RefrescarGrid();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            var cliente = dgvClientes.CurrentRow.DataBoundItem as Cliente;
            if (MessageBox.Show($"¿Seguro que desea eliminar al cliente '{cliente.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                controladora.EliminarClientePorCodigo(cliente.Codigo, out string mensaje);
                MessageBox.Show(mensaje);
                RefrescarGrid();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var codigo = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(codigo))
            {
                RefrescarGrid();
            }
            else
            {
                var resultado = controladora.BuscarPorCodigo(codigo);
                dgvClientes.DataSource = resultado != null ? new List<Cliente> { resultado } : new List<Cliente>();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            var clienteSeleccionado = dgvClientes.CurrentRow.DataBoundItem as Cliente;
            var form = new FormularioEditarClientes(clienteSeleccionado);
            if (form.ShowDialog() == DialogResult.OK)
            {
                controladora.ModificarCliente(form.ClienteEditado, out string mensaje);
                MessageBox.Show(mensaje);
                RefrescarGrid();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}