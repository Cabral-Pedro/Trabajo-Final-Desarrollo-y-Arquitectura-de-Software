using Controladora;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioProductos : Form
    {
        private readonly ControladoraProductos controladora = new ControladoraProductos();

        public FormularioProductos()
        {
            InitializeComponent();
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = controladora.ObtenerTodos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(codigo))
            {
                RefrescarGrid();
            }
            else
            {
                var producto = controladora.BuscarPorCodigo(codigo);
                dgvProductos.DataSource = producto != null ? new List<Producto> { producto } : new List<Producto>();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new FormularioEditarProductos();
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (controladora.AgregarProducto(form.ProductoEditado, out string mensaje))
                    MessageBox.Show("Producto agregado exitosamente.");
                else
                    MessageBox.Show(mensaje);

                RefrescarGrid();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            var producto = dgvProductos.CurrentRow.DataBoundItem as Producto;
            var form = new FormularioEditarProductos(producto);
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (controladora.ModificarProductoPorCodigo(form.ProductoEditado, out string mensaje))
                    MessageBox.Show("Producto modificado correctamente.");
                else
                    MessageBox.Show(mensaje);

                RefrescarGrid();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            var producto = dgvProductos.CurrentRow.DataBoundItem as Producto;
            if (MessageBox.Show($"¿Seguro que desea eliminar el producto '{producto.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (controladora.EliminarProductoPorCodigo(producto.Codigo, out string mensaje))
                    MessageBox.Show("Producto eliminado exitosamente.");
                else
                    MessageBox.Show(mensaje);

                RefrescarGrid();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
