using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Controladora;
using Modelo;

namespace Vista_Principal
{
    public partial class FormularioReportes : Form
    {
        private readonly ControladoraFacturas controladoraFacturas = new ControladoraFacturas();
        private System.Windows.Forms.Timer timerBusqueda;

        public FormularioReportes()
        {
            InitializeComponent();
            timerBusqueda = new System.Windows.Forms.Timer();
            timerBusqueda.Interval = 500;
            timerBusqueda.Tick += TimerBusqueda_Tick;

            txtBusqueda.TextChanged += TxtBusqueda_TextChanged;
            dgvFacturas.AutoGenerateColumns = false;
            ConfigurarDgv();
        }


        private void ConfigurarDgv()
        {
            dgvFacturas.Columns.Clear();

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NroFactura",
                HeaderText = "N° Factura",
                Width = 100
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Fecha",
                HeaderText = "Fecha",
                Width = 120,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Cliente.Nombre",  // acceder al nombre del cliente
                HeaderText = "Cliente",
                Width = 250
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Total",
                HeaderText = "Total",
                Width = 100,
                DefaultCellStyle = { Format = "C2" }
            });
        }

        private void TxtBusqueda_TextChanged(object sender, EventArgs e)
        {
            timerBusqueda.Stop();
            timerBusqueda.Start();
        }

        private void TimerBusqueda_Tick(object sender, EventArgs e)
        {
            timerBusqueda.Stop();
            RealizarBusqueda();
        }

        private void RealizarBusqueda()
        {
            string texto = txtBusqueda.Text.Trim();
            if (string.IsNullOrEmpty(texto))
            {
                dgvFacturas.DataSource = null;
                return;
            }

            string textoMinuscula = texto.ToLower();
            List<Factura> resultados = new List<Factura>();

            // Buscar por número de factura
            resultados.AddRange(controladoraFacturas.BuscarPorNumero(texto));

            // Buscar clientes particulares con DNI que contenga el texto
            var particulares = Context.Instancia.Clientes
                .OfType<ClienteParticular>()
                .Where(cp => cp.Dni.ToLower().Contains(textoMinuscula))
                .ToList();

            // Buscar clientes empresa con CUIT que contenga el texto
            var empresas = Context.Instancia.Clientes
                .OfType<ClienteEmpresa>()
                .Where(ce => ce.Cuit.ToLower().Contains(textoMinuscula))
                .ToList();

            var clientesEncontrados = particulares.Cast<Cliente>()
                .Concat(empresas.Cast<Cliente>())
                .ToList();

            foreach (var cliente in clientesEncontrados)
            {
                var facturasCliente = controladoraFacturas.BuscarPorCliente(cliente.Nombre);
                resultados.AddRange(facturasCliente);
            }

            // Eliminar duplicados por Id
            resultados = resultados.GroupBy(f => f.Id).Select(g => g.First()).ToList();

            dgvFacturas.DataSource = resultados;
        }


        private void dgvFacturas_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dgvFacturas.Rows[e.RowIndex].DataBoundItem is Factura factura)
                {
                    var verFactura = new FormularioVerFactura(factura);
                    verFactura.ShowDialog();
                }
            }
        }

    }
}
