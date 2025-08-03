using Modelo;
using System;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioEditarCategorias : Form
    {
        public Categoria CategoriaEditada { get; private set; }
        private bool esModificacion;

        public FormularioEditarCategorias()
        {
            InitializeComponent();
            this.Text = "Agregar Categoría";
            esModificacion = false;

            // Asignar eventos
            txtCodigo.KeyPress += txtCodigo_KeyPress;
        }

        public FormularioEditarCategorias(Categoria categoriaExistente) : this()
        {
            if (categoriaExistente != null)
            {
                esModificacion = true;
                this.Text = "Modificar Categoría";
                CategoriaEditada = categoriaExistente;

                txtCodigo.Text = categoriaExistente.Codigo.ToString();
                txtNombre.Text = categoriaExistente.Nombre;
                txtDescripcion.Text = categoriaExistente.Descripcion;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debe completar todos los campos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            

            if (CategoriaEditada == null)
                CategoriaEditada = new Categoria();

            CategoriaEditada.Codigo = txtCodigo.Text.Trim();
            CategoriaEditada.Nombre = txtNombre.Text.Trim();
            CategoriaEditada.Descripcion = txtDescripcion.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir letras y control (como Backspace)
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}

