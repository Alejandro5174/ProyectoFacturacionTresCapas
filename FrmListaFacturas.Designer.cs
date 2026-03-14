namespace Pantallas_Sistema_Facturacion
{
    partial class FrmListaFacturas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbelTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.txtBuscar = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.dgFacturas = new System.Windows.Forms.DataGridView();
            this.IdFactura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DtmFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Idcliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumValorTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.borrar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Editar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.BtnBuscar = new MaterialSkin.Controls.MaterialRaisedButton();
            this.BtnNuevo = new MaterialSkin.Controls.MaterialRaisedButton();
            this.BtnSalir = new MaterialSkin.Controls.MaterialRaisedButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgFacturas)).BeginInit();
            this.SuspendLayout();
            // 
            // lbelTitulo
            // 
            this.lbelTitulo.AutoSize = true;
            this.lbelTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lbelTitulo.Depth = 0;
            this.lbelTitulo.Font = new System.Drawing.Font("Roboto", 11F);
            this.lbelTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbelTitulo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbelTitulo.Location = new System.Drawing.Point(347, 81);
            this.lbelTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lbelTitulo.Name = "lbelTitulo";
            this.lbelTitulo.Size = new System.Drawing.Size(103, 24);
            this.lbelTitulo.TabIndex = 4;
            this.lbelTitulo.Text = "FACTURAS";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BackColor = System.Drawing.SystemColors.Control;
            this.txtBuscar.Depth = 0;
            this.txtBuscar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtBuscar.Hint = "Buscar por Cliente";
            this.txtBuscar.Location = new System.Drawing.Point(90, 170);
            this.txtBuscar.MaxLength = 32767;
            this.txtBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PasswordChar = '\0';
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.SelectionLength = 0;
            this.txtBuscar.SelectionStart = 0;
            this.txtBuscar.Size = new System.Drawing.Size(346, 28);
            this.txtBuscar.TabIndex = 5;
            this.txtBuscar.TabStop = false;
            this.txtBuscar.UseSystemPasswordChar = false;
            // 
            // dgFacturas
            // 
            this.dgFacturas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgFacturas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdFactura,
            this.DtmFecha,
            this.Idcliente,
            this.NumValorTotal,
            this.borrar,
            this.Editar});
            this.dgFacturas.Location = new System.Drawing.Point(74, 221);
            this.dgFacturas.Name = "dgFacturas";
            this.dgFacturas.RowHeadersWidth = 51;
            this.dgFacturas.RowTemplate.Height = 24;
            this.dgFacturas.Size = new System.Drawing.Size(712, 230);
            this.dgFacturas.TabIndex = 8;
            this.dgFacturas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgFacturas_CellContentClick);
            // 
            // IdFactura
            // 
            this.IdFactura.DataPropertyName = "IdFactura";
            this.IdFactura.HeaderText = "ID";
            this.IdFactura.MinimumWidth = 6;
            this.IdFactura.Name = "IdFactura";
            this.IdFactura.Width = 80;
            // 
            // DtmFecha
            // 
            this.DtmFecha.DataPropertyName = "DtmFecha";
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.DtmFecha.DefaultCellStyle = dataGridViewCellStyle1;
            this.DtmFecha.HeaderText = "FECHA";
            this.DtmFecha.MinimumWidth = 6;
            this.DtmFecha.Name = "DtmFecha";
            this.DtmFecha.Width = 125;
            // 
            // Idcliente
            // 
            this.Idcliente.DataPropertyName = "IdCliente";
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            this.Idcliente.DefaultCellStyle = dataGridViewCellStyle2;
            this.Idcliente.HeaderText = "CLIENTE";
            this.Idcliente.MinimumWidth = 6;
            this.Idcliente.Name = "Idcliente";
            this.Idcliente.ReadOnly = true;
            this.Idcliente.Width = 125;
            // 
            // NumValorTotal
            // 
            this.NumValorTotal.DataPropertyName = "NumValorTotal";
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.NumValorTotal.DefaultCellStyle = dataGridViewCellStyle3;
            this.NumValorTotal.HeaderText = "TOTAL.FACTURA";
            this.NumValorTotal.MinimumWidth = 6;
            this.NumValorTotal.Name = "NumValorTotal";
            this.NumValorTotal.ToolTipText = "Total Factura";
            this.NumValorTotal.Width = 125;
            // 
            // borrar
            // 
            this.borrar.HeaderText = "BORRAR";
            this.borrar.MinimumWidth = 6;
            this.borrar.Name = "borrar";
            this.borrar.Text = "BORRAR";
            this.borrar.UseColumnTextForButtonValue = true;
            this.borrar.Width = 80;
            // 
            // Editar
            // 
            this.Editar.HeaderText = "EDITAR";
            this.Editar.MinimumWidth = 6;
            this.Editar.Name = "Editar";
            this.Editar.Text = "EDITAR";
            this.Editar.ToolTipText = "EDITAR";
            this.Editar.UseColumnTextForButtonValue = true;
            this.Editar.Width = 80;
            // 
            // BtnBuscar
            // 
            this.BtnBuscar.AutoSize = true;
            this.BtnBuscar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnBuscar.Depth = 0;
            this.BtnBuscar.Icon = null;
            this.BtnBuscar.Location = new System.Drawing.Point(556, 170);
            this.BtnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnBuscar.Name = "BtnBuscar";
            this.BtnBuscar.Primary = true;
            this.BtnBuscar.Size = new System.Drawing.Size(88, 36);
            this.BtnBuscar.TabIndex = 10;
            this.BtnBuscar.Text = "BUSCAR";
            this.BtnBuscar.UseVisualStyleBackColor = true;
            this.BtnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.AutoSize = true;
            this.BtnNuevo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnNuevo.Depth = 0;
            this.BtnNuevo.Icon = null;
            this.BtnNuevo.Location = new System.Drawing.Point(708, 170);
            this.BtnNuevo.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Primary = true;
            this.BtnNuevo.Size = new System.Drawing.Size(78, 36);
            this.BtnNuevo.TabIndex = 11;
            this.BtnNuevo.Text = "NUEVO";
            this.BtnNuevo.UseVisualStyleBackColor = true;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // BtnSalir
            // 
            this.BtnSalir.AutoSize = true;
            this.BtnSalir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnSalir.Depth = 0;
            this.BtnSalir.Icon = null;
            this.BtnSalir.Location = new System.Drawing.Point(717, 479);
            this.BtnSalir.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Primary = true;
            this.BtnSalir.Size = new System.Drawing.Size(69, 36);
            this.BtnSalir.TabIndex = 12;
            this.BtnSalir.Text = "SALIR";
            this.BtnSalir.UseVisualStyleBackColor = true;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // FrmListaFacturas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 544);
            this.Controls.Add(this.BtnSalir);
            this.Controls.Add(this.BtnNuevo);
            this.Controls.Add(this.BtnBuscar);
            this.Controls.Add(this.dgFacturas);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lbelTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmListaFacturas";
            this.Text = "FrmListaFactutras";
            this.Load += new System.EventHandler(this.FrmListaFactutras_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgFacturas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel lbelTitulo;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtBuscar;
        private System.Windows.Forms.DataGridView dgFacturas;
        private MaterialSkin.Controls.MaterialRaisedButton BtnBuscar;
        private MaterialSkin.Controls.MaterialRaisedButton BtnNuevo;
        private MaterialSkin.Controls.MaterialRaisedButton BtnSalir;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdFactura;
        private System.Windows.Forms.DataGridViewTextBoxColumn DtmFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn Idcliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumValorTotal;
        private System.Windows.Forms.DataGridViewButtonColumn borrar;
        private System.Windows.Forms.DataGridViewButtonColumn Editar;
    }
}