using Modelo;
using System;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioEditarClientes : Form
    {
        public Cliente ClienteEditado { get; private set; }

        private bool esModificacion;

        public FormularioEditarClientes()
        {
            InitializeComponent();
            this.Text = "Agregar Cliente";
            esModificacion = false;

            comboBox1.SelectedIndex = 0; // Por defecto "Particular"
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            txtDNI.Visible = lblDNI.Visible = false;
            txtCUIT.Visible = lblCUIT.Visible = false;
            txtRazonSocial.Visible = lblRazonSocial.Visible = false;

            txtDNI.KeyPress += TxtSoloNumeros_KeyPress;
            txtCUIT.KeyPress += TxtSoloNumeros_KeyPress;
        }

        public FormularioEditarClientes(Cliente clienteExistente) : this()
        {
            if (clienteExistente != null)
            {
                esModificacion = true;
                this.Text = "Modificar Cliente";
                ClienteEditado = clienteExistente;

                txtCodigo.Text = clienteExistente.Codigo;
                txtNombre.Text = clienteExistente.Nombre;
                txtDireccion.Text = clienteExistente.Direccion;
                txtContacto.Text = clienteExistente.Contacto;

                if (clienteExistente is ClienteParticular particular)
                {
                    comboBox1.SelectedItem = "Particular";
                    txtDNI.Visible = lblDNI.Visible = true;
                    txtCUIT.Visible = lblCUIT.Visible = false;
                    txtRazonSocial.Visible = lblRazonSocial.Visible = false;
                    txtDNI.Text = particular.Dni;
                }
                else if (clienteExistente is ClienteEmpresa empresa)
                {
                    comboBox1.SelectedItem = "Empresa";
                    txtCUIT.Visible = lblCUIT.Visible = true;
                    txtRazonSocial.Visible = lblRazonSocial.Visible = true;
                    txtDNI.Visible = lblDNI.Visible = false;
                    txtCUIT.Text = empresa.Cuit;
                    txtRazonSocial.Text = empresa.RazonSocial;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones comunes
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                string.IsNullOrWhiteSpace(txtContacto.Text))
            {
                MessageBox.Show("Debe completar todos los campos generales (Código, Nombre, Dirección, Contacto).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipoSeleccionado = comboBox1.SelectedItem?.ToString();

            if (tipoSeleccionado == "Particular")
            {
                if (string.IsNullOrWhiteSpace(txtDNI.Text))
                {
                    MessageBox.Show("Debe ingresar el DNI del cliente particular.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (tipoSeleccionado == "Empresa")
            {
                if (string.IsNullOrWhiteSpace(txtCUIT.Text) || string.IsNullOrWhiteSpace(txtRazonSocial.Text))
                {
                    MessageBox.Show("Debe completar CUIT y Razón Social para clientes empresa.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Crear instancia si es nuevo
            if (ClienteEditado == null)
            {
                ClienteEditado = tipoSeleccionado == "Empresa"
                    ? new ClienteEmpresa()
                    : new ClienteParticular();
            }

            // Campos comunes
            ClienteEditado.Codigo = txtCodigo.Text.Trim();
            ClienteEditado.Nombre = txtNombre.Text.Trim();
            ClienteEditado.Direccion = txtDireccion.Text.Trim();
            ClienteEditado.Contacto = txtContacto.Text.Trim();

            // Campos específicos
            if (ClienteEditado is ClienteEmpresa empresa)
            {
                empresa.Cuit = txtCUIT.Text.Trim();
                empresa.RazonSocial = txtRazonSocial.Text.Trim();
            }
            else if (ClienteEditado is ClienteParticular particular)
            {
                particular.Dni = txtDNI.Text.Trim();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipoSeleccionado = comboBox1.SelectedItem?.ToString();

            if (tipoSeleccionado == "Particular")
            {
                lblDNI.Visible = txtDNI.Visible = true;
                lblCUIT.Visible = txtCUIT.Visible = false;
                lblRazonSocial.Visible = txtRazonSocial.Visible = false;
            }
            else if (tipoSeleccionado == "Empresa")
            {
                lblCUIT.Visible = txtCUIT.Visible = true;
                lblRazonSocial.Visible = txtRazonSocial.Visible = true;
                lblDNI.Visible = txtDNI.Visible = false;
            }
        }

        private void TxtSoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo números y teclas de control (ej. backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
