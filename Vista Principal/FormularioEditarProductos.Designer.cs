using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vista_Principal
{
    partial class FormularioEditarProductos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            lblStock = new Label();
            txtStock = new TextBox();
            lblCategoria = new Label();
            cbCategorias = new ComboBox();
            lblProveedor = new Label();
            cbProveedores = new ComboBox();
            lblTipoProducto = new Label();
            cbTipoProducto = new ComboBox();
            lblTipoAccesorio = new Label();
            txtTipoAccesorio = new TextBox();
            lblVoltaje = new Label();
            txtVoltaje = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.Location = new Point(50, 30);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(100, 36);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(262, 27);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(200, 39);
            txtCodigo.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.Location = new Point(50, 70);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(118, 36);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(262, 67);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 39);
            txtNombre.TabIndex = 3;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Location = new Point(50, 110);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(150, 36);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(262, 107);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(200, 39);
            txtDescripcion.TabIndex = 5;
            // 
            // lblMarca
            // 
            lblMarca.Location = new Point(50, 150);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(118, 36);
            lblMarca.TabIndex = 6;
            lblMarca.Text = "Marca:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(262, 147);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(200, 39);
            txtMarca.TabIndex = 7;
            // 
            // lblPrecio
            // 
            lblPrecio.Location = new Point(50, 190);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(118, 36);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(262, 187);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(200, 39);
            txtPrecio.TabIndex = 9;
            // 
            // lblStock
            // 
            lblStock.Location = new Point(50, 230);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(109, 36);
            lblStock.TabIndex = 10;
            lblStock.Text = "Stock:";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(262, 227);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(200, 39);
            txtStock.TabIndex = 11;
            // 
            // lblCategoria
            // 
            lblCategoria.Location = new Point(50, 270);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(150, 37);
            lblCategoria.TabIndex = 12;
            lblCategoria.Text = "Categoría:";
            // 
            // cbCategorias
            // 
            cbCategorias.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategorias.Location = new Point(262, 267);
            cbCategorias.Name = "cbCategorias";
            cbCategorias.Size = new Size(200, 40);
            cbCategorias.TabIndex = 13;
            // 
            // lblProveedor
            // 
            lblProveedor.Location = new Point(50, 310);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(150, 40);
            lblProveedor.TabIndex = 14;
            lblProveedor.Text = "Proveedor:";
            // 
            // cbProveedores
            // 
            cbProveedores.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProveedores.Location = new Point(262, 307);
            cbProveedores.Name = "cbProveedores";
            cbProveedores.Size = new Size(200, 40);
            cbProveedores.TabIndex = 15;
            // 
            // lblTipoProducto
            // 
            lblTipoProducto.Location = new Point(50, 350);
            lblTipoProducto.Name = "lblTipoProducto";
            lblTipoProducto.Size = new Size(215, 40);
            lblTipoProducto.TabIndex = 16;
            lblTipoProducto.Text = "Tipo de Producto:";
            // 
            // cbTipoProducto
            // 
            cbTipoProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipoProducto.Items.AddRange(new object[] { "Accesorio", "Electrónico" });
            cbTipoProducto.Location = new Point(262, 347);
            cbTipoProducto.Name = "cbTipoProducto";
            cbTipoProducto.Size = new Size(200, 40);
            cbTipoProducto.TabIndex = 17;
            // 
            // lblTipoAccesorio
            // 
            lblTipoAccesorio.Location = new Point(50, 390);
            lblTipoAccesorio.Name = "lblTipoAccesorio";
            lblTipoAccesorio.Size = new Size(215, 40);
            lblTipoAccesorio.TabIndex = 18;
            lblTipoAccesorio.Text = "Tipo de Accesorio:";
            lblTipoAccesorio.Visible = false;
            // 
            // txtTipoAccesorio
            // 
            txtTipoAccesorio.Location = new Point(262, 387);
            txtTipoAccesorio.Name = "txtTipoAccesorio";
            txtTipoAccesorio.Size = new Size(200, 39);
            txtTipoAccesorio.TabIndex = 19;
            txtTipoAccesorio.Visible = false;
            // 
            // lblVoltaje
            // 
            lblVoltaje.Location = new Point(50, 430);
            lblVoltaje.Name = "lblVoltaje";
            lblVoltaje.Size = new Size(118, 36);
            lblVoltaje.TabIndex = 20;
            lblVoltaje.Text = "Voltaje:";
            lblVoltaje.Visible = false;
            // 
            // txtVoltaje
            // 
            txtVoltaje.Location = new Point(262, 427);
            txtVoltaje.Name = "txtVoltaje";
            txtVoltaje.Size = new Size(200, 39);
            txtVoltaje.TabIndex = 21;
            txtVoltaje.Visible = false;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(135, 492);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(121, 49);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(262, 492);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(121, 49);
            btnCancelar.TabIndex = 23;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormularioEditarProductos
            // 
            ClientSize = new Size(536, 627);
            Controls.Add(lblCodigo);
            Controls.Add(txtCodigo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblMarca);
            Controls.Add(txtMarca);
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            Controls.Add(lblStock);
            Controls.Add(txtStock);
            Controls.Add(lblCategoria);
            Controls.Add(cbCategorias);
            Controls.Add(lblProveedor);
            Controls.Add(cbProveedores);
            Controls.Add(lblTipoProducto);
            Controls.Add(cbTipoProducto);
            Controls.Add(lblTipoAccesorio);
            Controls.Add(txtTipoAccesorio);
            Controls.Add(lblVoltaje);
            Controls.Add(txtVoltaje);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormularioEditarProductos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar Producto";
            ResumeLayout(false);
            PerformLayout();
        }

        // Declaraciones de controles
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblMarca;
        private TextBox txtMarca;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Label lblStock;
        private TextBox txtStock;
        private Label lblCategoria;
        private ComboBox cbCategorias;
        private Label lblProveedor;
        private ComboBox cbProveedores;
        private Label lblTipoProducto;
        private ComboBox cbTipoProducto;
        private Label lblTipoAccesorio;
        private TextBox txtTipoAccesorio;
        private Label lblVoltaje;
        private TextBox txtVoltaje;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
