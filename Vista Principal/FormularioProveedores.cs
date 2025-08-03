using Controladora;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioProveedores : Form
    {
        private readonly ControladoraProveedores controladora = new ControladoraProveedores();

        public FormularioProveedores()
        {
            InitializeComponent();
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = controladora.ObtenerTodos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new FormularioEditarProveedor();
            if (form.ShowDialog() == DialogResult.OK)
            {
                controladora.AgregarProveedor(form.ProveedorEditado, out string mensaje);
                MessageBox.Show(mensaje);
                RefrescarGrid();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null) return;

            var proveedor = dgvProveedores.CurrentRow.DataBoundItem as Proveedor;
            if (MessageBox.Show($"¿Seguro que desea eliminar al proveedor '{proveedor.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                controladora.EliminarProveedorPorCodigo(proveedor.Codigo, out string mensaje);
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
                dgvProveedores.DataSource = resultado != null ? new List<Proveedor> { resultado } : new List<Proveedor>();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null) return;

            var proveedorSeleccionado = dgvProveedores.CurrentRow.DataBoundItem as Proveedor;
            var form = new FormularioEditarProveedor(proveedorSeleccionado);
            if (form.ShowDialog() == DialogResult.OK)
            {
                controladora.ModificarProveedor(form.ProveedorEditado, out string mensaje);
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
