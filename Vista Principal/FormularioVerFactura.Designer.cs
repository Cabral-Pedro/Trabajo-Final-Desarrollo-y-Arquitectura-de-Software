namespace Vista_Principal
{
    partial class FormularioVerFactura
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblNroFactura = new Label();
            lblFecha = new Label();
            lblCliente = new Label();
            lblDetalle = new Label();
            dgvDetalle = new DataGridView();
            lblTotal = new Label();
            txtNroFactura = new TextBox();
            txtFecha = new TextBox();
            txtCliente = new TextBox();
            txtTotal = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(200, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(215, 59);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "FACTURA";
            // 
            // lblNroFactura
            // 
            lblNroFactura.AutoSize = true;
            lblNroFactura.Location = new Point(30, 70);
            lblNroFactura.Name = "lblNroFactura";
            lblNroFactura.Size = new Size(129, 32);
            lblNroFactura.TabIndex = 1;
            lblNroFactura.Text = "N° Factura:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(300, 70);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(81, 32);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 110);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(94, 32);
            lblCliente.TabIndex = 5;
            lblCliente.Text = "Cliente:";
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetalle.Location = new Point(30, 150);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(141, 37);
            lblDetalle.TabIndex = 7;
            lblDetalle.Text = "DETALLES";
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.ColumnHeadersHeight = 46;
            dgvDetalle.Location = new Point(30, 180);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersWidth = 82;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(530, 200);
            dgvDetalle.TabIndex = 8;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(374, 435);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(85, 32);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "TOTAL:";
            // 
            // txtNroFactura
            // 
            txtNroFactura.Location = new Point(120, 70);
            txtNroFactura.Name = "txtNroFactura";
            txtNroFactura.ReadOnly = true;
            txtNroFactura.Size = new Size(150, 39);
            txtNroFactura.TabIndex = 2;
            // 
            // txtFecha
            // 
            txtFecha.Location = new Point(360, 70);
            txtFecha.Name = "txtFecha";
            txtFecha.ReadOnly = true;
            txtFecha.Size = new Size(120, 39);
            txtFecha.TabIndex = 4;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(120, 110);
            txtCliente.Name = "txtCliente";
            txtCliente.ReadOnly = true;
            txtCliente.Size = new Size(360, 39);
            txtCliente.TabIndex = 6;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(465, 432);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(130, 39);
            txtTotal.TabIndex = 10;
            // 
            // FormularioVerFactura
            // 
            ClientSize = new Size(770, 598);
            Controls.Add(lblTitulo);
            Controls.Add(lblNroFactura);
            Controls.Add(txtNroFactura);
            Controls.Add(lblFecha);
            Controls.Add(txtFecha);
            Controls.Add(lblCliente);
            Controls.Add(txtCliente);
            Controls.Add(lblDetalle);
            Controls.Add(dgvDetalle);
            Controls.Add(lblTotal);
            Controls.Add(txtTotal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormularioVerFactura";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Visualizar Factura";
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblNroFactura;
        private Label lblFecha;
        private Label lblCliente;
        private Label lblDetalle;
        private Label lblTotal;
        private TextBox txtNroFactura;
        private TextBox txtFecha;
        private TextBox txtCliente;
        private TextBox txtTotal;
        private DataGridView dgvDetalle;
    }
}
