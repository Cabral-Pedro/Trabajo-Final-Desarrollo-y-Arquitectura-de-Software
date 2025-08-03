using Modelo;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Vista_Principal
{
    public partial class FormularioVerFactura : Form
    {
        public FormularioVerFactura(Factura factura)
        {
            InitializeComponent();
            CargarDatos(factura);
        }

        private void CargarDatos(Factura factura)
        {
            if (factura == null)
            {
                MessageBox.Show("Factura no encontrada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            txtNroFactura.Text = factura.NroFactura;
            txtFecha.Text = factura.Fecha.ToString("dd/MM/yyyy");
            txtCliente.Text = factura.Cliente?.Nombre ?? "Sin cliente";
            txtTotal.Text = factura.Total.ToString("C2");

            dgvDetalle.DataSource = factura.Detalles.Select(d => new
            {
                Producto = d.Producto.Nombre,
                Tipo = d.Producto is ProductoAccesorio ? "Accesorio" : "Electrónico",
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario.ToString("C2"),
                Subtotal = d.Subtotal.ToString("C2")
            }).ToList();
        }
    }
}
