using Modelo;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioEditarProductos : Form
    {
        public Producto ProductoEditado { get; private set; }
        private bool esModificacion;

        public FormularioEditarProductos()
        {
            InitializeComponent();
            this.Text = "Agregar Producto";
            esModificacion = false;
            CargarCombos();

            cbTipoProducto.SelectedIndexChanged += cbTipoProducto_SelectedIndexChanged;
            txtPrecio.KeyPress += SoloDecimales;
            txtStock.KeyPress += SoloNumeros;
            txtVoltaje.KeyPress += SoloNumeros;
        }

        public FormularioEditarProductos(Producto productoExistente) : this()
        {
            if (productoExistente != null)
            {
                esModificacion = true;
                this.Text = "Modificar Producto";
                ProductoEditado = productoExistente;

                txtCodigo.Text = productoExistente.Codigo;
                txtNombre.Text = productoExistente.Nombre;
                txtDescripcion.Text = productoExistente.Descripcion;
                txtMarca.Text = productoExistente.Marca;
                txtPrecio.Text = productoExistente.Precio.ToString();
                txtStock.Text = productoExistente.Stock.ToString();

                cbCategorias.SelectedItem = productoExistente.Categoria;
                cbProveedores.SelectedItem = productoExistente.Proveedor;

                if (productoExistente is ProductoAccesorio accesorio)
                {
                    cbTipoProducto.SelectedItem = "Accesorio";
                    txtTipoAccesorio.Text = accesorio.TipoAccesorio;
                }
                else if (productoExistente is ProductoElectronico electronico)
                {
                    cbTipoProducto.SelectedItem = "Electrónico";
                    txtVoltaje.Text = electronico.Voltaje.ToString();
                }
            }
        }

        private void CargarCombos()
        {
            cbCategorias.DataSource = Context.Instancia.Categorias.ToList();
            cbCategorias.DisplayMember = "Nombre";
            cbCategorias.ValueMember = "Id";

            cbProveedores.DataSource = Context.Instancia.Proveedores.ToList();
            cbProveedores.DisplayMember = "Nombre";
            cbProveedores.ValueMember = "Id";
        }

        private void cbTipoProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cbTipoProducto.SelectedItem?.ToString();
            lblTipoAccesorio.Visible = txtTipoAccesorio.Visible = tipo == "Accesorio";
            lblVoltaje.Visible = txtVoltaje.Visible = tipo == "Electrónico";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text) ||
                cbTipoProducto.SelectedItem == null ||
                cbCategorias.SelectedItem == null ||
                cbProveedores.SelectedItem == null)
            {
                MessageBox.Show("Debe completar todos los campos obligatorios.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = cbTipoProducto.SelectedItem.ToString();

            if (tipo == "Accesorio" && string.IsNullOrWhiteSpace(txtTipoAccesorio.Text))
            {
                MessageBox.Show("Debe especificar el tipo de accesorio.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (tipo == "Electrónico" && string.IsNullOrWhiteSpace(txtVoltaje.Text))
            {
                MessageBox.Show("Debe ingresar el voltaje del producto electrónico.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out var precio))
            {
                MessageBox.Show("El precio debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtStock.Text, out var stock))
            {
                MessageBox.Show("El stock debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ProductoEditado == null)
            {
                ProductoEditado = tipo == "Accesorio" ? new ProductoAccesorio() : new ProductoElectronico();
            }

            ProductoEditado.Codigo = txtCodigo.Text.Trim();
            ProductoEditado.Nombre = txtNombre.Text.Trim();
            ProductoEditado.Descripcion = txtDescripcion.Text.Trim();
            ProductoEditado.Marca = txtMarca.Text.Trim();
            ProductoEditado.Precio = precio;
            ProductoEditado.Stock = stock;

            ProductoEditado.Categoria = (Categoria)cbCategorias.SelectedItem;
            ProductoEditado.CategoriaId = ProductoEditado.Categoria.Id;

            ProductoEditado.Proveedor = (Proveedor)cbProveedores.SelectedItem;
            ProductoEditado.ProveedorId = ProductoEditado.Proveedor.Id;

            if (ProductoEditado is ProductoAccesorio accesorio)
                accesorio.TipoAccesorio = txtTipoAccesorio.Text.Trim();
            else if (ProductoEditado is ProductoElectronico electronico)
            {
                if (!int.TryParse(txtVoltaje.Text, out var voltaje))
                {
                    MessageBox.Show("El voltaje debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                electronico.Voltaje = voltaje;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SoloNumeros(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }

        private void SoloDecimales(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                e.Handled = true;

            if (e.KeyChar == ',' && txt.Text.Contains(","))
                e.Handled = true;
        }
    }
}
