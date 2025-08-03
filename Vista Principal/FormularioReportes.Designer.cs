namespace Vista_Principal
{
    partial class FormularioReportes
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblBusqueda;
        private System.Windows.Forms.TextBox txtBusqueda;
        private System.Windows.Forms.DataGridView dgvFacturas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblBusqueda = new Label();
            txtBusqueda = new TextBox();
            dgvFacturas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            SuspendLayout();
            // 
            // lblBusqueda
            // 
            lblBusqueda.AutoSize = true;
            lblBusqueda.Location = new Point(20, 20);
            lblBusqueda.Name = "lblBusqueda";
            lblBusqueda.Size = new Size(424, 37);
            lblBusqueda.TabIndex = 0;
            lblBusqueda.Text = "Buscar por DNI, CUIT o Nº Factura:";
            // 
            // txtBusqueda
            // 
            txtBusqueda.Location = new Point(20, 60);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.Size = new Size(500, 43);
            txtBusqueda.TabIndex = 1;
            // 
            // dgvFacturas
            // 
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;
            dgvFacturas.AllowUserToResizeRows = false;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Location = new Point(20, 125);
            dgvFacturas.MultiSelect = false;
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.ReadOnly = true;
            dgvFacturas.RowHeadersVisible = false;
            dgvFacturas.RowHeadersWidth = 82;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.Size = new Size(750, 400);
            dgvFacturas.TabIndex = 2;
            dgvFacturas.CellDoubleClick += dgvFacturas_CellDoubleClick_1;
            // 
            // FormularioReportes
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 559);
            Controls.Add(lblBusqueda);
            Controls.Add(txtBusqueda);
            Controls.Add(dgvFacturas);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormularioReportes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Facturas";
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
