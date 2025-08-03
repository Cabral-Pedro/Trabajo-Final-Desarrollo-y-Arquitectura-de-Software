namespace Vista_Principal
{
    partial class FormularioEditarClientes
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
        private Label lblCUIT;
        private TextBox txtCUIT;
        private Label lblRazonSocial;
        private TextBox txtRazonSocial;
        private Label lblDNI;
        private TextBox txtDNI;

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
            label1 = new Label();
            comboBox1 = new ComboBox();
            lblDNI = new Label();
            txtDNI = new TextBox();
            lblCUIT = new Label();
            txtCUIT = new TextBox();
            lblRazonSocial = new Label();
            txtRazonSocial = new TextBox();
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
            txtCodigo.Location = new Point(246, 33);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(200, 39);
            txtCodigo.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(246, 78);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 39);
            txtNombre.TabIndex = 3;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(246, 123);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(200, 39);
            txtDireccion.TabIndex = 5;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(246, 168);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(200, 39);
            txtContacto.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(99, 377);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(134, 49);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(286, 377);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 49);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 220);
            label1.Name = "label1";
            label1.Size = new Size(66, 32);
            label1.TabIndex = 10;
            label1.Text = "Tipo:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Particular", "Empresa" });
            comboBox1.Location = new Point(246, 220);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(200, 40);
            comboBox1.TabIndex = 11;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(83, 269);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(60, 32);
            lblDNI.TabIndex = 12;
            lblDNI.Text = "DNI:";
            lblDNI.Visible = false;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(246, 266);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(200, 39);
            txtDNI.TabIndex = 13;
            txtDNI.Visible = false;
            // 
            // lblCUIT
            // 
            lblCUIT.AutoSize = true;
            lblCUIT.Location = new Point(83, 269);
            lblCUIT.Name = "lblCUIT";
            lblCUIT.Size = new Size(69, 32);
            lblCUIT.TabIndex = 14;
            lblCUIT.Text = "CUIT:";
            lblCUIT.Visible = false;
            // 
            // txtCUIT
            // 
            txtCUIT.Location = new Point(246, 266);
            txtCUIT.Name = "txtCUIT";
            txtCUIT.Size = new Size(200, 39);
            txtCUIT.TabIndex = 15;
            txtCUIT.Visible = false;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Location = new Point(83, 319);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(153, 32);
            lblRazonSocial.TabIndex = 16;
            lblRazonSocial.Text = "Razón Social:";
            lblRazonSocial.Visible = false;
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Location = new Point(246, 316);
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.Size = new Size(200, 39);
            txtRazonSocial.TabIndex = 17;
            txtRazonSocial.Visible = false;
            // 
            // FormularioEditarClientes
            // 
            ClientSize = new Size(485, 502);
            Controls.Add(comboBox1);
            Controls.Add(label1);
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
            Controls.Add(lblDNI);
            Controls.Add(txtDNI);
            Controls.Add(lblCUIT);
            Controls.Add(txtCUIT);
            Controls.Add(lblRazonSocial);
            Controls.Add(txtRazonSocial);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormularioEditarClientes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar Cliente";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
        private ComboBox comboBox1;
    }
}