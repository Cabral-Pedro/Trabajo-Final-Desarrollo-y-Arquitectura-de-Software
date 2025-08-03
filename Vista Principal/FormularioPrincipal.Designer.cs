namespace Vista_Principal
{
    partial class FormularioPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            btnFacturacion = new Button();
            btnGestor = new Button();
            btnReportes = new Button();
            var tableLayoutPanel = new TableLayoutPanel();

            SuspendLayout();

            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 3;
            tableLayoutPanel.RowCount = 1;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Padding = new Padding(20);
            tableLayoutPanel.Controls.Add(btnGestor, 0, 0);
            tableLayoutPanel.Controls.Add(btnFacturacion, 1, 0);
            tableLayoutPanel.Controls.Add(btnReportes, 2, 0);

            // 
            // btnGestor
            // 
            btnGestor.Dock = DockStyle.Fill;
            btnGestor.Text = "Gestor";
            btnGestor.Click += btnGestor_Click;

            // 
            // btnFacturacion
            // 
            btnFacturacion.Dock = DockStyle.Fill;
            btnFacturacion.Text = "Facturación";
            btnFacturacion.Click += btnFacturacion_Click;

            // 
            // btnReportes
            // 
            btnReportes.Dock = DockStyle.Fill;
            btnReportes.Text = "Reportes";
            btnReportes.Click += btnReportes_Click;

            // 
            // FormularioPrincipal
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 200);
            Controls.Add(tableLayoutPanel);
            Font = new Font("Segoe UI", 10F);
            Name = "FormularioPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tienda";
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button btnFacturacion;
        private Button btnGestor;
        private Button btnReportes;
    }
}
