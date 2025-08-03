using Modelo;
using System;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioEditarProveedor : Form
    {
        public Proveedor ProveedorEditado { get; private set; }

        private bool esModificacion;

        public FormularioEditarProveedor()
        {
            InitializeComponent();
            this.Text = "Agregar Proveedor";
            esModificacion = false;
        }

        public FormularioEditarProveedor(Proveedor proveedorExistente) : this()
        {
            if (proveedorExistente != null)
            {
                esModificacion = true;
                this.Text = "Modificar Proveedor";
                ProveedorEditado = proveedorExistente;

                txtCodigo.Text = proveedorExistente.Codigo;
                txtNombre.Text = proveedorExistente.Nombre;
                txtDireccion.Text = proveedorExistente.Direccion;
                txtContacto.Text = proveedorExistente.Contacto;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                string.IsNullOrWhiteSpace(txtContacto.Text))
            {
                MessageBox.Show("Debe completar todos los campos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ProveedorEditado == null)
                ProveedorEditado = new Proveedor();

            ProveedorEditado.Codigo = txtCodigo.Text.Trim();
            ProveedorEditado.Nombre = txtNombre.Text.Trim();
            ProveedorEditado.Direccion = txtDireccion.Text.Trim();
            ProveedorEditado.Contacto = txtContacto.Text.Trim();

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
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtContacto_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
