namespace Vista_Principal
{
    partial class FormularioFacturacion
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblNroFactura;
        private TextBox txtNroFactura;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblCliente;
        private ComboBox cmbClientes;
        private Label lblProducto;
        private ComboBox cmbProductos;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Button btnAgregarDetalle;
        private Button btnEliminarDetalle;
        private Button btnModificarDetalle; // Nuevo botón
        private DataGridView dgvDetalles;
        private Label lblTotal;
        private TextBox txtTotal;
        private Button btnGuardar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNroFactura = new Label();
            txtNroFactura = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblCliente = new Label();
            cmbClientes = new ComboBox();
            lblProducto = new Label();
            cmbProductos = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            btnAgregarDetalle = new Button();
            btnEliminarDetalle = new Button();
            btnModificarDetalle = new Button();
            dgvDetalles = new DataGridView();
            lblTotal = new Label();
            txtTotal = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            txtDescuento = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // lblNroFactura
            // 
            lblNroFactura.Location = new Point(21, 14);
            lblNroFactura.Name = "lblNroFactura";
            lblNroFactura.Size = new Size(154, 30);
            lblNroFactura.TabIndex = 1;
            lblNroFactura.Text = "N° Factura:";
            // 
            // txtNroFactura
            // 
            txtNroFactura.Location = new Point(181, 14);
            txtNroFactura.Name = "txtNroFactura";
            txtNroFactura.Size = new Size(181, 43);
            txtNroFactura.TabIndex = 2;
            // 
            // lblFecha
            // 
            lblFecha.Location = new Point(404, 14);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(91, 30);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(501, 12);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(231, 43);
            dtpFecha.TabIndex = 4;
            // 
            // lblCliente
            // 
            lblCliente.Location = new Point(21, 64);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(131, 30);
            lblCliente.TabIndex = 5;
            lblCliente.Text = "Cliente:";
            // 
            // cmbClientes
            // 
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClientes.Location = new Point(181, 66);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(551, 45);
            cmbClientes.TabIndex = 6;
            // 
            // lblProducto
            // 
            lblProducto.Location = new Point(21, 125);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(131, 30);
            lblProducto.TabIndex = 7;
            lblProducto.Text = "Producto:";
            // 
            // cmbProductos
            // 
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.Location = new Point(181, 117);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(231, 45);
            cmbProductos.TabIndex = 8;
            // 
            // lblCantidad
            // 
            lblCantidad.Location = new Point(20, 176);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(154, 30);
            lblCantidad.TabIndex = 9;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(181, 168);
            nudCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(91, 43);
            nudCantidad.TabIndex = 10;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrecio
            // 
            lblPrecio.Location = new Point(445, 125);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(91, 30);
            lblPrecio.TabIndex = 11;
            lblPrecio.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(542, 122);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(131, 43);
            txtPrecio.TabIndex = 12;
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Location = new Point(765, 12);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(250, 60);
            btnAgregarDetalle.TabIndex = 13;
            btnAgregarDetalle.Text = "Agregar";
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // btnEliminarDetalle
            // 
            btnEliminarDetalle.Location = new Point(765, 80);
            btnEliminarDetalle.Name = "btnEliminarDetalle";
            btnEliminarDetalle.Size = new Size(250, 60);
            btnEliminarDetalle.TabIndex = 14;
            btnEliminarDetalle.Text = "Eliminar";
            btnEliminarDetalle.Click += btnEliminarDetalle_Click;
            // 
            // btnModificarDetalle
            // 
            btnModificarDetalle.Location = new Point(765, 146);
            btnModificarDetalle.Name = "btnModificarDetalle";
            btnModificarDetalle.Size = new Size(250, 60);
            btnModificarDetalle.TabIndex = 15;
            btnModificarDetalle.Text = "Modificar";
            btnModificarDetalle.Click += btnModificarDetalle_Click;
            // 
            // dgvDetalles
            // 
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.ColumnHeadersHeight = 46;
            dgvDetalles.Location = new Point(20, 270);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersWidth = 82;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(995, 231);
            dgvDetalles.TabIndex = 16;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(795, 535);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(80, 40);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(895, 535);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(120, 43);
            txtTotal.TabIndex = 18;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(20, 529);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(132, 46);
            btnGuardar.TabIndex = 19;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(181, 529);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(127, 46);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.Location = new Point(391, 176);
            label1.Name = "label1";
            label1.Size = new Size(154, 30);
            label1.TabIndex = 21;
            label1.Text = "Descuento:";
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(551, 176);
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(181, 43);
            txtDescuento.TabIndex = 22;
            // 
            // FormularioFacturacion
            // 
            ClientSize = new Size(1130, 669);
            Controls.Add(label1);
            Controls.Add(txtDescuento);
            Controls.Add(lblNroFactura);
            Controls.Add(txtNroFactura);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(lblCliente);
            Controls.Add(cmbClientes);
            Controls.Add(lblProducto);
            Controls.Add(cmbProductos);
            Controls.Add(lblCantidad);
            Controls.Add(nudCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(btnEliminarDetalle);
            Controls.Add(btnModificarDetalle);
            Controls.Add(dgvDetalles);
            Controls.Add(lblTotal);
            Controls.Add(txtTotal);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Font = new Font("Segoe UI", 10F);
            Name = "FormularioFacturacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Facturación";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
        private TextBox txtDescuento;
    }
}
