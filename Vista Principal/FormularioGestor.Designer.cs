namespace Vista_Principal
{
    partial class FormularioGestor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            btnProveedores = new Button();
            btnProductos = new Button();
            btnCategorias = new Button();
            btnClientes = new Button();
            var tableLayoutPanel = new TableLayoutPanel();

            SuspendLayout();

            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 2;
            tableLayoutPanel.RowCount = 2;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Padding = new Padding(20);
            tableLayoutPanel.Controls.Add(btnProductos, 0, 0);
            tableLayoutPanel.Controls.Add(btnProveedores, 1, 0);
            tableLayoutPanel.Controls.Add(btnCategorias, 0, 1);
            tableLayoutPanel.Controls.Add(btnClientes, 1, 1);

            // 
            // btnProductos
            // 
            btnProductos.Dock = DockStyle.Fill;
            btnProductos.Text = "Productos";
            btnProductos.Click += btnProductos_Click;

            // 
            // btnProveedores
            // 
            btnProveedores.Dock = DockStyle.Fill;
            btnProveedores.Text = "Proveedores";
            btnProveedores.Click += btnProveedores_Click;

            // 
            // btnCategorias
            // 
            btnCategorias.Dock = DockStyle.Fill;
            btnCategorias.Text = "Categorías";
            btnCategorias.Click += btnCategorias_Click;

            // 
            // btnClientes
            // 
            btnClientes.Dock = DockStyle.Fill;
            btnClientes.Text = "Clientes";
            btnClientes.Click += btnClientes_Click;

            // 
            // FormularioGestor
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 300);
            Controls.Add(tableLayoutPanel);
            Name = "FormularioGestor";
            Text = "Gestor";
            ResumeLayout(false);
        }

        #endregion

        private Button btnProveedores;
        private Button btnProductos;
        private Button btnCategorias;
        private Button btnClientes;
    }
}
