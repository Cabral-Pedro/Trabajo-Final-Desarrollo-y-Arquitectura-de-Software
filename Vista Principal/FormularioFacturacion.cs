using Controladora;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioFacturacion : Form
    {
        private readonly ControladoraClientes controladoraClientes = new();
        private readonly ControladoraProductos controladoraProductos = new();
        private readonly ControladoraFacturas controladoraFacturas = new();
        private readonly ControladoraDetalles controladoraDetalles = new();

        private List<DetalleFactura> detalles = new();

        public FormularioFacturacion()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            CargarClientes();
            CargarProductos();

            dtpFecha.Value = DateTime.Now;
            txtPrecio.ReadOnly = true;
            txtTotal.ReadOnly = true;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 1000;

            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.MultiSelect = false;

            cmbProductos.SelectedIndexChanged += CmbProductos_SelectedIndexChanged;

            ActualizarGrilla();
        }

        private void CargarClientes()
        {
            cmbClientes.DataSource = controladoraClientes.ObtenerTodos();
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Id";
        }

        private void CargarProductos()
        {
            cmbProductos.DataSource = controladoraProductos.ObtenerTodos();
            cmbProductos.DisplayMember = "Nombre";
            cmbProductos.ValueMember = "Id";
        }

        private void CmbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedItem is Producto producto)
            {
                txtPrecio.Text = producto.Precio.ToString("0.00");
                nudCantidad.Value = 1;
            }
            else
            {
                txtPrecio.Clear();
            }
        }

        private bool ValidarDetalleSeleccionado(out string mensaje)
        {
            mensaje = "";

            if (cmbProductos.SelectedItem == null)
            {
                mensaje = "Debe seleccionar un producto.";
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                mensaje = "Precio inválido.";
                return false;
            }

            if (!int.TryParse(txtDescuento.Text, out int desc) && !string.IsNullOrWhiteSpace(txtDescuento.Text))
            {
                mensaje = "El descuento debe ser un número entero entre 1 y 99.";
                return false;
            }

            int cantidad = (int)nudCantidad.Value;
            if (cantidad <= 0)
            {
                mensaje = "La cantidad debe ser mayor a cero.";
                return false;
            }

            Producto producto = (Producto)cmbProductos.SelectedItem;
            if (cantidad > producto.Stock)
            {
                mensaje = $"Stock insuficiente. Stock disponible: {producto.Stock}";
                return false;
            }

            return true;
        }

        private void ActualizarGrilla()
        {
            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = detalles.Select(d => new
            {
                Producto = d.Producto.Nombre,
                Tipo = d.Producto is ProductoAccesorio ? "Accesorio" : "Electrónico",
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario.ToString("0.00"),
                Subtotal = d.Subtotal.ToString("0.00")
            }).ToList();

            txtTotal.Text = detalles.Sum(d => d.Subtotal).ToString("0.00");
        }

        private void LimpiarDetalleInput()
        {
            cmbProductos.SelectedIndex = -1;
            txtPrecio.Clear();
            nudCantidad.Value = 1;
            txtDescuento.Clear();
        }

        private void LimpiarFormulario()
        {
            txtNroFactura.Clear();
            dtpFecha.Value = DateTime.Now;
            cmbClientes.SelectedIndex = -1;
            detalles.Clear();
            ActualizarGrilla();
            LimpiarDetalleInput();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (!ValidarDetalleSeleccionado(out string mensaje))
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Producto productoOriginal = (Producto)cmbProductos.SelectedItem;
            Producto productoTemp = controladoraProductos.ObtenerProductoPorCodigo(productoOriginal.Codigo);

            int cantidad = (int)nudCantidad.Value;

            if (int.TryParse(txtDescuento.Text, out int porcentaje))
                productoTemp.AplicarDescuento(porcentaje);

            if (detalles.Any(d => d.ProductoId == productoTemp.Id))
            {
                MessageBox.Show("El producto ya está agregado en los detalles.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var detalle = new DetalleFactura
            {
                Producto = productoTemp,
                ProductoId = productoTemp.Id,
                Cantidad = cantidad,
                PrecioUnitario = productoTemp.Precio
            };

            detalles.Add(detalle);
            ActualizarGrilla();
            LimpiarDetalleInput();
        }

        private void btnModificarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un detalle para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = dgvDetalles.SelectedRows[0].Index;
            DetalleFactura detalleExistente = detalles[idx];

            Producto productoOriginal = controladoraProductos.ObtenerProductoPorCodigo(detalleExistente.Producto.Codigo);
            cmbProductos.SelectedItem = productoOriginal;
            nudCantidad.Value = detalleExistente.Cantidad;
            txtPrecio.Text = detalleExistente.PrecioUnitario.ToString("0.00");
            txtDescuento.Clear();

            detalles.RemoveAt(idx);
            ActualizarGrilla();
        }

        private void btnEliminarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un detalle para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = dgvDetalles.SelectedRows[0].Index;
            detalles.RemoveAt(idx);
            ActualizarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFactura(out string mensaje))
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var factura = new Factura
            {
                NroFactura = txtNroFactura.Text.Trim(),
                Fecha = dtpFecha.Value,
                ClienteId = ((Cliente)cmbClientes.SelectedItem).Id,
                Detalles = detalles
            };

            if (controladoraFacturas.ExisteNumeroFactura(factura.NroFactura))
            {
                MessageBox.Show("Ya existe una factura con ese número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var det in factura.Detalles)
            {
                Producto p = controladoraProductos.BuscarPorCodigo(det.Producto.Codigo);
                if (p == null || p.Stock < det.Cantidad)
                {
                    MessageBox.Show($"Stock insuficiente para el producto {det.Producto.Nombre}. Stock disponible: {p?.Stock ?? 0}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string resultado = controladoraFacturas.Agregar(factura);

            if (resultado != "Factura registrada correctamente.")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var det in factura.Detalles)
            {
                Producto prod = controladoraProductos.BuscarPorCodigo(det.Producto.Codigo);
                prod.AjustarStock(-det.Cantidad);
            }

            MessageBox.Show("Factura guardada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarFormulario();
        }

        private bool ValidarFactura(out string mensaje)
        {
            mensaje = "";

            if (string.IsNullOrWhiteSpace(txtNroFactura.Text))
            {
                mensaje = "Debe ingresar el número de factura.";
                return false;
            }

            if (dtpFecha.Value.Date > DateTime.Now.Date)
            {
                mensaje = "La fecha de la factura no puede ser futura.";
                return false;
            }

            if (cmbClientes.SelectedItem == null)
            {
                mensaje = "Debe seleccionar un cliente.";
                return false;
            }

            if (detalles.Count == 0)
            {
                mensaje = "Debe agregar al menos un detalle.";
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}
