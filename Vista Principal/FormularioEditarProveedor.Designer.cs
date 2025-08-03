namespace Vista_Principal
{
    partial class FormularioEditarProveedor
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
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblContacto;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.TextBox txtContacto;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        private void InitializeComponent()
        {
            lblCodigo = new Label();
            lblNombre = new Label();
            lblDireccion = new Label();
            lblContacto = new Label();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtDireccion = new TextBox();
            txtContacto = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(83, 33);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(96, 32);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(79, 81);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(107, 32);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(79, 126);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(119, 32);
            lblDireccion.TabIndex = 4;
            lblDireccion.Text = "Dirección:";
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Location = new Point(83, 171);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(115, 32);
            lblContacto.TabIndex = 6;
            lblContacto.Text = "Contacto:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(204, 33);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(200, 39);
            txtCodigo.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(204, 78);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 39);
            txtNombre.TabIndex = 3;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(204, 123);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(200, 39);
            txtDireccion.TabIndex = 5;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(204, 168);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(200, 39);
            txtContacto.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(83, 271);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(134, 49);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(270, 271);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 49);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormularioEditarProveedor
            // 
            ClientSize = new Size(492, 395);
            Controls.Add(lblCodigo);
            Controls.Add(txtCodigo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblDireccion);
            Controls.Add(txtDireccion);
            Controls.Add(lblContacto);
            Controls.Add(txtContacto);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormularioEditarProveedor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar Proveedor";
            ResumeLayout(false);
            PerformLayout();
        }

    }
}