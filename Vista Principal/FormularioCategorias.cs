using Controladora;
using Modelo;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioCategorias : Form
    {
        private readonly ControladoraCategoria controladora = new ControladoraCategoria();

        public FormularioCategorias()
        {
            InitializeComponent();
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = controladora.ObtenerTodas();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            dgvCategorias.DataSource = controladora.Buscar(termino);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new FormularioEditarCategorias();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    controladora.AgregarCategoria(form.CategoriaEditada);
                    MessageBox.Show("Categoría agregada correctamente.");
                    RefrescarGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar la categoría:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;

            var categoria = dgvCategorias.CurrentRow.DataBoundItem as Categoria;
            if (categoria == null) return;

            var form = new FormularioEditarCategorias(categoria);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    controladora.ModificarCategoria(form.CategoriaEditada);
                    MessageBox.Show("Categoría modificada correctamente.");
                    RefrescarGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al modificar la categoría:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;

            var categoria = dgvCategorias.CurrentRow.DataBoundItem as Categoria;
            if (categoria == null) return;

            var confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar la categoría '{categoria.Nombre}'?",
                                               "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    controladora.EliminarCategoria(categoria.Id);
                    MessageBox.Show("Categoría eliminada correctamente.");
                    RefrescarGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar la categoría:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
